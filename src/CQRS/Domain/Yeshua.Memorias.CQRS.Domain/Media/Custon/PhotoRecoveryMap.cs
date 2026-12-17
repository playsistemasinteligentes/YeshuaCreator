using System.Buffers.Binary;

namespace Dominio.Media;

public sealed class PhotoRecoveryMap
{
    private const int HeaderSize = 16;
    private const int MaximumPhotos = 1_000_000;
    private readonly byte[] _bytes;

    private PhotoRecoveryMap(byte[] bytes) => _bytes = bytes;

    public int Fps => BinaryPrimitives.ReadUInt16LittleEndian(_bytes.AsSpan(2));
    public int FramesPerPhoto => BinaryPrimitives.ReadInt32LittleEndian(_bytes.AsSpan(4));
    public int ReferenceFrame => BinaryPrimitives.ReadInt32LittleEndian(_bytes.AsSpan(8));
    public int PhotoCount => BinaryPrimitives.ReadInt32LittleEndian(_bytes.AsSpan(12));
    public long TotalFrames => (long)PhotoCount * FramesPerPhoto;
    public string Encode() => Convert.ToBase64String(_bytes);

    public int PhotoId(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, PhotoCount);
        return BinaryPrimitives.ReadInt32LittleEndian(_bytes.AsSpan(HeaderSize + index * 4));
    }

    public int Rotation(int index)
    {
        _ = PhotoId(index);
        return _bytes[1] == 0 ? 0 : ((_bytes[HeaderSize + PhotoCount * 4 + index / 4] >> ((index % 4) * 2)) & 3) * 90;
    }

    public long Frame(int index)
    {
        _ = PhotoId(index);
        return (long)index * FramesPerPhoto + ReferenceFrame;
    }

    public static PhotoRecoveryMap Create(int fps, int framesPerPhoto, IReadOnlyList<RecoveryMapPhoto> photos)
    {
        if (fps is < 1 or > 240 || framesPerPhoto <= 0 || photos.Count is < 1 or > MaximumPhotos)
            throw new ArgumentException("Referencia de recuperacao invalida.");
        var rotations = false;
        foreach (var photo in photos)
        {
            if (photo.PhotoId <= 0 || photo.Rotation is not (0 or 90 or 180 or 270))
                throw new ArgumentException("Foto ou orientacao invalida no mapa de recuperacao.");
            rotations |= photo.Rotation != 0;
        }
        var bytes = new byte[HeaderSize + photos.Count * 4 + (rotations ? (photos.Count + 3) / 4 : 0)];
        bytes[0] = 1;
        bytes[1] = rotations ? (byte)1 : (byte)0;
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(2), checked((ushort)fps));
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(4), framesPerPhoto);
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(8), framesPerPhoto / 2);
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(12), photos.Count);
        for (var i = 0; i < photos.Count; i++)
        {
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(HeaderSize + i * 4), photos[i].PhotoId);
            if (rotations)
                bytes[HeaderSize + photos.Count * 4 + i / 4] |= (byte)((photos[i].Rotation / 90) << ((i % 4) * 2));
        }
        return new(bytes);
    }

    public static bool TryDecode(string? encoded, out PhotoRecoveryMap? map)
    {
        map = null;
        if (string.IsNullOrEmpty(encoded) || encoded.Length > ((HeaderSize + MaximumPhotos * 4 + (MaximumPhotos + 3) / 4 + 2) / 3) * 4)
            return false;
        byte[] bytes;
        try { bytes = Convert.FromBase64String(encoded); }
        catch (FormatException) { return false; }
        if (bytes.Length < HeaderSize || bytes[0] != 1 || bytes[1] > 1)
            return false;
        var candidate = new PhotoRecoveryMap(bytes);
        var count = candidate.PhotoCount;
        if (count is < 1 or > MaximumPhotos || candidate.Fps is < 1 or > 240 || candidate.FramesPerPhoto <= 0
            || candidate.ReferenceFrame < 0 || candidate.ReferenceFrame >= candidate.FramesPerPhoto
            || bytes.Length != HeaderSize + count * 4 + (bytes[1] == 1 ? (count + 3) / 4 : 0))
            return false;
        for (var i = 0; i < count; i++)
            if (candidate.PhotoId(i) <= 0) return false;
        map = candidate;
        return true;
    }
}

public readonly record struct RecoveryMapPhoto(int PhotoId, int Rotation);
