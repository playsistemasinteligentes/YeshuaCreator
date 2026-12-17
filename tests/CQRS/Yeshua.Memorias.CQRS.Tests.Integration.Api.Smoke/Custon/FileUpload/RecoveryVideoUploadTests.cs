using Aplication.Interfaces.Services;
using Command.Interfaces.Patterns.FileStore;
using Command.Receivers.UseCase;
using Command.UseCase;
using Dominio.Interfaces;
using IRepository.Read;
using IRepository.Write;
using Microsoft.AspNetCore.Http;
using Repositorio.Outputs;
using RepositoryInterfaces.Patterns.UnitOfWork;
using static Yeshua.Memorias.Tests.PhotoUploadTests;

namespace Yeshua.Memorias.Tests;

[Trait("Category","BusinessSmoke")]
public class RecoveryVideoUploadTests
{
    [Fact]
    public async Task SequentialChunksFinalizeOneMp4WithoutCreatingPhotosAndDuplicatesAreIdempotent()
    {
        var rig=new Rig();
        var first=await rig.Send(0,false,[0,0,0,20,(byte)'f',(byte)'t',(byte)'y',(byte)'p',0,0,0,0]);
        Assert.Equal(200,first.StatusCode);Assert.False(first.Data.IsFinalized);
        var size=rig.Session.filesize;
        var repeated=await rig.Send(0,false,[9,9,9]);
        Assert.Equal(200,repeated.StatusCode);Assert.Equal(size,rig.Session.filesize);
        var final=await rig.Send(1,true,[1,2,3]);
        Assert.Equal(200,final.StatusCode);Assert.True(final.Data.IsFinalized);
        Assert.Equal(1,rig.Session.status);Assert.EndsWith("/video.mp4",rig.Session.filepath);
        Assert.Equal(size+3,rig.Files[rig.Session.filepath].LongLength);
        Assert.Single(rig.Files);
        Assert.True((await rig.Send(1,true,[1])).Data.IsFinalized);
    }

    [Fact]
    public async Task InvalidFileAndOutOfOrderChunksNeverFinalizeSession()
    {
        var rig=new Rig();
        Assert.Equal(400,(await rig.Send(1,true,[1])).StatusCode);Assert.Empty(rig.Files);
        Assert.Equal(400,(await rig.Send(0,true,new byte[12])).StatusCode);
        Assert.Equal(0,rig.Session.status);Assert.Contains("Rollback",rig.Transactions);
    }

    [Fact]
    public async Task OwnershipAndSizeAreValidatedBeforeSavingAnyBytes()
    {
        var rig=new Rig();rig.Session.userid=99;
        Assert.Equal(400,(await rig.Send(0,true,[1])).StatusCode);Assert.Empty(rig.Files);
        rig.Session.userid=8;
        Assert.Equal(400,(await rig.Send(0,true,new byte[8*1024*1024+1])).StatusCode);Assert.Empty(rig.Files);
    }

    private sealed class Rig
    {
        public yFileUploadDTO Session=new() {id=12,tenantid=7,userid=8,type="memorias.recovery-video",entitytype="PublicacaoAlbum",entityid="3",status=0,createdat=DateTime.UtcNow};
        public Dictionary<string,byte[]> Files=[];
        public List<string> Transactions=[];
        private readonly SendFileHandler _handler;
        public Rig()
        {
            var storage=TestProxy.For<IFileStorage>((method,args)=>{
                var key=method=="SaveAsync"?((StoragePath)args[1]!).Value:((StoragePath)args[0]!).Value;
                key=key.Replace('\\','/');
                if(method=="SaveAsync") {using var input=((IFormFile)args[0]!).OpenReadStream();using var output=new MemoryStream();input.CopyTo(output);Files[key]=output.ToArray();return Task.FromResult(new FileStorageResult {Path=key});}
                if(method=="OpenRead")return new MemoryStream(Files[key]);
                if(method=="OpenWrite")return new OnCloseStream(bytes=>Files[key]=bytes);
                if(method=="DeleteAsync") {Files.Remove(key);return Task.CompletedTask;}
                throw new InvalidOperationException(method);
            });
            var write=TestProxy.For<IyFileUploadWriteRepository>((method,args)=>{
                if(method=="LockRecoveryVideoUpload") return Session.userid==(int)args[2]!&&Session.tenantid==(int)args[1]!?Session:null;
                if(method=="SaveRecoveryVideoProgress") {Session.filepath=(string)args[1]!;Session.filesize=(long)args[2]!;Session.status=(bool)args[3]!?1:0;return null;}
                throw new InvalidOperationException(method);
            });
            _handler=new(TestProxy.For<IUnitOfWork>((method,_)=>{Transactions.Add(method);return null;}),
                TestProxy.For<Dominio.Interfaces.ILogger>(),TestProxy.For<IExecutionContext>((method,_)=>method switch {"get_TenantID"=>7,"get_UserId"=>8,_=>null}),
                TestProxy.For<IDomainTrackingPolicy>(),TestProxy.For<IyFileUploadReadRepository>((_,_)=>Session),write,storage,
                TestProxy.For<IAlbumReadRepository>(),TestProxy.For<IFotoWriteRepository>((_,_)=>throw new InvalidOperationException("Video cannot create a photo")),
                TestProxy.For<IAlbumFotoReadRepository>(),TestProxy.For<IAlbumFotoWriteRepository>());
        }
        public Task<RepositoryInterfaces.Patterns.Command.State<SendFileOutputCommand>> Send(int index,bool final,byte[] data)=>
            _handler.ExecuteAsync(new SendFileInputCommand {token="synthetic-video-session",ChunkIndex=index,IsFinalChunk=final,
                FileName="album.mp4",FileStream=new FormFile(new MemoryStream(data),0,data.LongLength,"FileStream","album.mp4")});
    }
    private sealed class OnCloseStream(Action<byte[]> closed):MemoryStream
    {protected override void Dispose(bool disposing){if(disposing)closed(ToArray());base.Dispose(disposing);}}
}
