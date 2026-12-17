using System.Text.Json;
using Aplication.Interfaces.Services;
using Command.Interfaces.Patterns.FileStore;
using Command.Media;
using Command.Receivers;
using Dominio.Media;
using Dominio.Patterns.Saga;
using Dominio.Saga;
using IRepository.Read;
using IRepository.Write;
using Repositorio.Outputs;
using RepositoryInterfaces.Patterns.UnitOfWork;
using static Yeshua.Memorias.Tests.PhotoUploadTests;

namespace Yeshua.Memorias.Tests;

[Trait("Category", "BusinessSmoke")]
public class PhotoRecoveryTests
{
    [Fact]
    public void CompactMapRoundTripsOrderFramesAndRotations()
    {
        var map = PhotoRecoveryMap.Create(30, 120, [new(31,0), new(7,180), new(99,90), new(31,270)]);
        Assert.True(PhotoRecoveryMap.TryDecode(map.Encode(), out var decoded));
        Assert.Equal(new[] {31,7,99,31}, Enumerable.Range(0,4).Select(decoded!.PhotoId));
        Assert.Equal(new[] {0,180,90,270}, Enumerable.Range(0,4).Select(decoded.Rotation));
        Assert.Equal(new long[] {60,180,300,420}, Enumerable.Range(0,4).Select(decoded.Frame));
        Assert.Equal(480, decoded.TotalFrames);
    }

    [Fact]
    public void ThousandPhotosUseAboutFiveKilobytesAndRejectCorruptMaps()
    {
        var map = PhotoRecoveryMap.Create(30,120,Enumerable.Range(1,1000).Select(id=>new RecoveryMapPhoto(id,0)).ToArray());
        Assert.InRange(map.Encode().Length,5300,5400);
        Assert.False(PhotoRecoveryMap.TryDecode(map.Encode()[..^4],out _));
        var bytes = Convert.FromBase64String(map.Encode()); bytes[0]=9;
        Assert.False(PhotoRecoveryMap.TryDecode(Convert.ToBase64String(bytes),out _));
        Assert.False(PhotoRecoveryMap.TryDecode("not base64",out _));
        Assert.Throws<ArgumentException>(()=>PhotoRecoveryMap.Create(30,120,[new(1,45)]));
    }

    [Fact]
    public async Task AvailabilityIsOnDemandAndDistinguishesMissingFromIoFailure()
    {
        var rig=new Rig();
        var result=await rig.Service.Inspect(5,0,default);
        Assert.Equal(new[] {2},result.Missing.Select(p=>p.Id)); Assert.Equal(1,result.Recoverable);
        Assert.True(result.VideoAvailable); Assert.Equal(1,rig.AvailabilityWrites);
        rig.StorageFailure=new IOException("synthetic storage unavailable");
        await Assert.ThrowsAsync<IOException>(()=>rig.Service.Inspect(5,0,default));
        Assert.Equal(1,rig.AvailabilityWrites);
    }

    [Fact]
    public async Task RejectsAnotherOwnerBeforeReadingFiles()
    {
        var rig=new Rig { Owner=99 };
        await Assert.ThrowsAsync<PhotoRecoveryException>(()=>rig.Service.Inspect(5,0,default));
        Assert.Empty(rig.Opened);
    }

    [Fact]
    public async Task RequestsOnlyMissingPhotosUsingCapturedFramesAndSourcePublication()
    {
        var rig=new Rig(); var correlation=await rig.Service.Request(5,3,null,default);
        Assert.NotNull(rig.SavedSaga); Assert.Equal("RecuperarFotosAlbumSaga",rig.SavedSaga!.Type);
        Assert.Equal("3",rig.SavedSaga.EntityId);
        var key=PhotoRecovery.ManifestKey(3,correlation);
        var manifest=JsonSerializer.Deserialize<RecoveryManifest>(rig.Files[key],PhotoRecovery.JsonOptions)!;
        Assert.Single(manifest.Photos); Assert.Equal(2,manifest.Photos[0].PhotoId);
        Assert.Equal(180,manifest.Photos[0].Frame); Assert.Equal(180,manifest.Photos[0].Rotation);
        Assert.Equal(30,manifest.Fps); Assert.Equal(360,manifest.TotalFrames);
        Assert.Equal(rig.VideoKey,manifest.SourceVideoStorageKey);
        Assert.Equal(new[] {"BeginTran","Commit"},rig.Transactions);
    }

    [Fact]
    public async Task ExistingRecoveryAndMissingVideoDoNotEnqueueNewWork()
    {
        var rig=new Rig { Job=new() { Status=1 } };
        await Assert.ThrowsAsync<PhotoRecoveryException>(()=>rig.Service.Request(5,3,null,default));
        Assert.Null(rig.SavedSaga);
        rig.Job=null; rig.Files.Remove(rig.VideoKey);
        var error=await Assert.ThrowsAsync<PhotoRecoveryException>(()=>rig.Service.Request(5,3,null,default));
        Assert.Contains("MP4",error.Message); Assert.Null(rig.SavedSaga);
    }

    [Fact]
    public async Task MissingLocalVideoUsesOnlyThePublishedVideoAndChannelWithoutCredentials()
    {
        var rig=new Rig { VideoId="abcdefghijk", ChannelId="UC"+new string('a',22), Privacy=2 };
        rig.Files.Remove(rig.VideoKey);
        var correlation=await rig.Service.Request(5,3,null,default);
        var json=System.Text.Encoding.UTF8.GetString(rig.Files[PhotoRecovery.ManifestKey(3,correlation)]);
        var manifest=JsonSerializer.Deserialize<RecoveryManifest>(json,PhotoRecovery.JsonOptions)!;
        Assert.Equal(new RecoveryYouTubeSource("direct",rig.VideoId,rig.ChannelId,"unlisted"),manifest.YouTubeSource);
        Assert.Equal(rig.VideoKey,manifest.SourceVideoStorageKey);
        Assert.DoesNotContain("accessToken",json,StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("clientSecret",json,StringComparison.OrdinalIgnoreCase);
        Assert.Single(manifest.Photos);
    }

    [Theory]
    [InlineData(1,60,"abcdefghijk")]
    [InlineData(2,40,"abcdefghijk")]
    [InlineData(2,60,"https://foreign.test/video")]
    public async Task PrivateUnpublishedOrInvalidReferencesNeverStartAnonymousDownloads(int privacy,int status,string video)
    {
        var rig=new Rig { VideoId=video,ChannelId="UC"+new string('a',22),Privacy=privacy,PublicationStatus=status };
        rig.Files.Remove(rig.VideoKey);
        await Assert.ThrowsAsync<PhotoRecoveryException>(()=>rig.Service.Request(5,3,null,default));
        Assert.Null(rig.SavedSaga);
    }

    [Fact]
    public async Task LocalVideoTakesPrecedenceOverRemoteDownload()
    {
        var rig=new Rig { VideoId="abcdefghijk",ChannelId="UC"+new string('a',22),Privacy=2 };
        var correlation=await rig.Service.Request(5,3,null,default);
        var manifest=JsonSerializer.Deserialize<RecoveryManifest>(rig.Files[PhotoRecovery.ManifestKey(3,correlation)],PhotoRecovery.JsonOptions)!;
        Assert.Null(manifest.YouTubeSource);
    }

    [Fact]
    public async Task WrongUploadTokenOrFailedConcurrencyGuardCannotStartRecovery()
    {
        var rig=new Rig();
        await Assert.ThrowsAsync<PhotoRecoveryException>(()=>rig.Service.Request(5,3,"someone-elses-video",default));
        rig.AllowLock=false;
        await Assert.ThrowsAsync<PhotoRecoveryException>(()=>rig.Service.Request(5,3,null,default));
        Assert.Null(rig.SavedSaga); Assert.Contains("Rollback",rig.Transactions);
    }

    [Fact]
    public async Task ApplyKeepsOriginalThatReappearedAndUpdatesOnlyMissingPhoto()
    {
        var rig=new Rig(); var correlation=await rig.Service.Request(5,3,null,default);
        var manifest=JsonSerializer.Deserialize<RecoveryManifest>(rig.Files[PhotoRecovery.ManifestKey(3,correlation)],PhotoRecovery.JsonOptions)!;
        var frame=manifest.Photos.Single();
        rig.Files[frame.OutputStorageKey]=new byte[] {255,216,255,1,2,3};
        await rig.Service.Apply(manifest,default);
        Assert.Equal(new[] {2},rig.Applied);
        rig.Applied.Clear(); rig.Files[frame.PreviousKey]=[1];
        await rig.Service.Apply(manifest,default);
        Assert.Empty(rig.Applied);
    }

    [Fact]
    public void ManifestRetryUsesCapturedOrderDurationAndRotationAfterAlbumEdits()
    {
        var map=PhotoRecoveryMap.Create(30,120,[new(2,90),new(1,180)]).Encode();
        using var output=new MemoryStream();
        var handler=new PrepararManifestoAlbumHandler(
            TestProxy.For<IPublicacaoAlbumReadRepository>((method,_)=>method=="GetRecoveryMap"?map:new PublicacaoAlbumDTO {id=3,albumid=5}),
            TestProxy.For<IPublicacaoAlbumWriteRepository>((method,args)=>{if(method=="CaptureRecoveryMap"){Assert.Equal(map,args[1]);return true;}return null;}),
            TestProxy.For<IAlbumReadRepository>((_,_)=>new AlbumDTO {id=5,segundosporfoto=19}),
            TestProxy.For<IAlbumFotoReadRepository>((_,_)=>new[] {new AlbumFotoDTO {fotoid=1,ordem=1},new AlbumFotoDTO {fotoid=2,ordem=2}}),
            TestProxy.For<IFotoReadRepository>((_,args)=>new FotoDTO {storagekey=$"volatile/memorias/photos/7/12/{args[0]}.png"}),
            TestProxy.For<IFileStorage>((method,_)=>method=="ExistsAsync"?Task.FromResult(true):output));
        var saga=new PublicarAlbumYouTubeSaga();saga.Start("3","PublicacaoAlbumEntity");
        handler.Execute(saga,saga.Steps.First());
        using var json=JsonDocument.Parse(output.ToArray());
        Assert.Equal(4,json.RootElement.GetProperty("secondsPerPhoto").GetInt32());
        var photos=json.RootElement.GetProperty("photos");
        Assert.EndsWith("/2.png",photos[0].GetProperty("storageKey").GetString());
        Assert.Equal(90,photos[0].GetProperty("rotationDegrees").GetInt32());
        Assert.Equal(180,photos[1].GetProperty("rotationDegrees").GetInt32());
    }

    [Fact]
    public void ReturnMustMatchRecoveryCorrelationAndItsManifest()
    {
        var handler=new ExtrairFotosVideoHandler(null!,null!);
        var saga=new RecuperarFotosAlbumSaga();saga.Start("3","PublicacaoAlbumEntity");var step=saga.Steps.First();
        var message=new RenderAlbumResultMessage {CorrelationId="other-job",Status="media.album.photos.recover.completed",
            Result=new RenderAlbumResultPayload {OutputStorageKey=PhotoRecovery.ManifestKey(3,saga.CorrelationId.ToString())}};
        Assert.Throws<SagaStepExecutionException>(()=>handler.ApplyResponse(saga,step,JsonSerializer.Serialize(message)));
        message.CorrelationId=step.CorrelationId;message.Result.OutputStorageKey="volatile/memorias/publicacoes/99/video.mp4";
        Assert.Throws<SagaStepExecutionException>(()=>handler.ApplyResponse(saga,step,JsonSerializer.Serialize(message)));
        message.Result.OutputStorageKey=PhotoRecovery.ManifestKey(3,saga.CorrelationId.ToString());
        handler.ApplyResponse(saga,step,JsonSerializer.Serialize(message));
    }

    private sealed class Rig
    {
        public int Owner=8, AvailabilityWrites;
        public string? VideoId, ChannelId;
        public int? Privacy;
        public int PublicationStatus=60;
        public bool AllowLock=true;
        public Exception? StorageFailure;
        public RecoveryJob? Job;
        public SagaBase? SavedSaga;
        public List<string> Opened=[];
        public List<string> Transactions=[];
        public List<int> Applied=[];
        public Dictionary<string,byte[]> Files=[];
        public string VideoKey="volatile/memorias/publicacoes/3/video.mp4";
        public PhotoRecovery Service;
        public Rig()
        {
            var photos=Enumerable.Range(1,3).Select(id=>new RecoveryPhoto {Id=id,UploadId=id,StorageKey=$"volatile/memorias/photos/7/{id}/original.jpg"}).ToArray();
            Files[photos[0].StorageKey]=[1];Files[photos[2].StorageKey]=[1];Files[VideoKey]=[1];
            var map=PhotoRecoveryMap.Create(30,120,[new(1,0),new(2,180),new(3,0)]).Encode();
            var read=TestProxy.For<IPublicacaoAlbumReadRepository>((method,args)=>method switch {
                "GetRecoveryPhotos"=>photos,
                "GetRecoveryPublication"=>new RecoveryPublication {Id=3,AlbumId=5,Map=map,VideoKey=VideoKey,
                    YouTubeVideoId=VideoId,ChannelId=ChannelId,Privacy=Privacy,Status=PublicationStatus},
                "GetRecoveryJob"=>Job,_=>null});
            var write=TestProxy.For<IPublicacaoAlbumWriteRepository>((method,args)=> {
                if(method=="SavePhotoAvailability") AvailabilityWrites++;
                if(method=="LockPhotoRecovery") return AllowLock;
                if(method=="ApplyRecoveredPhoto") {Applied.Add((int)args[2]!);return true;}
                return null;
            });
            var storage=TestProxy.For<IFileStorage>((method,args)=> {
                var key=((StoragePath)args[0]!).Value.Replace('\\','/');
                if(method=="OpenRead") {Opened.Add(key);if(StorageFailure!=null)throw StorageFailure;return Files.TryGetValue(key,out var data)?new MemoryStream(data):throw new FileNotFoundException();}
                if(method=="OpenWrite") return new OnCloseStream(bytes=>Files[key]=bytes);
                throw new InvalidOperationException(method);
            });
            Service=new PhotoRecovery(
                TestProxy.For<IAlbumReadRepository>((_,_)=>new AlbumDTO {id=5,tenantid=7,userid=Owner}),read,write,
                TestProxy.For<IyFileUploadReadRepository>(),
                TestProxy.For<IySagaWriteRepository>((_,args)=>{SavedSaga=(SagaBase)args[0]!;return null;}),storage,
                TestProxy.For<IUnitOfWork>((method,_)=>{Transactions.Add(method);return null;}),
                TestProxy.For<IExecutionContext>((method,_)=>method switch {"get_TenantID"=>7,"get_UserId"=>8,"get_ProcessingScope"=>"test",_=>null}));
        }
    }
    private sealed class OnCloseStream(Action<byte[]> closed):MemoryStream
    { protected override void Dispose(bool disposing) {if(disposing)closed(ToArray());base.Dispose(disposing);} }
}
