using System.Buffers.Binary;

namespace NoMoreTears.Modules.Trust.Applications.Services.Files;

/// <summary>
///     Checks that the content of an evidence file matches its declared type.
/// </summary>
public static class FileSignatures
{
    /// <summary>
    ///     Number of leading bytes enough to recognize every allowed type, including the compatible brands of an ISO media file.
    /// </summary>
    public const int HeaderLength = 64;

    private const int BrandLength = 4;

    private const int MajorBrandOffset = 8;

    private const int CompatibleBrandsOffset = 16;

    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] Riff = "RIFF"u8.ToArray();
    private static readonly byte[] Webp = "WEBP"u8.ToArray();
    private static readonly byte[] Pdf = "%PDF-"u8.ToArray();
    private static readonly byte[] FileTypeBox = "ftyp"u8.ToArray();

    // Brands of HEIC images. Generic HEIF brands (mif1, msf1) are also used by AVIF, so they need a HEIC compatible brand.
    private static readonly byte[][] HeicBrands =
    [
        "heic"u8.ToArray(),
        "heix"u8.ToArray(),
        "hevc"u8.ToArray(),
        "hevx"u8.ToArray(),
        "heim"u8.ToArray(),
        "heis"u8.ToArray()
    ];

    private static readonly byte[][] GenericHeifBrands =
    [
        "mif1"u8.ToArray(),
        "msf1"u8.ToArray()
    ];

    private static readonly byte[][] AvifBrands =
    [
        "avif"u8.ToArray(),
        "avis"u8.ToArray()
    ];

    // Major brands of MP4 video. QuickTime, 3GP and other ISO media files are not MP4.
    private static readonly byte[][] Mp4Brands =
    [
        "isom"u8.ToArray(),
        "iso2"u8.ToArray(),
        "iso3"u8.ToArray(),
        "iso4"u8.ToArray(),
        "iso5"u8.ToArray(),
        "iso6"u8.ToArray(),
        "mp41"u8.ToArray(),
        "mp42"u8.ToArray(),
        "avc1"u8.ToArray(),
        "dash"u8.ToArray(),
        "mmp4"u8.ToArray(),
        "MSNV"u8.ToArray(),
        "M4V "u8.ToArray(),
        "M4VH"u8.ToArray(),
        "M4VP"u8.ToArray()
    ];

    public static bool Matches(ReadOnlySpan<byte> content, string contentType)
    {
        ArgumentNullException.ThrowIfNull(contentType);

        return contentType.ToUpperInvariant() switch
        {
            "IMAGE/JPEG" => content.StartsWith(Jpeg),
            "IMAGE/PNG" => content.StartsWith(Png),
            "IMAGE/WEBP" => content.Length >= 12 && content.StartsWith(Riff) && content[8..12].SequenceEqual(Webp),
            "IMAGE/HEIC" => IsFileType(content) && IsHeic(content),
            "VIDEO/MP4" => IsFileType(content) && IsOneOf(MajorBrand(content), Mp4Brands),
            "APPLICATION/PDF" => content.StartsWith(Pdf),
            _ => false
        };
    }

    public static string ExtensionFor(string contentType)
    {
        ArgumentNullException.ThrowIfNull(contentType);

        return contentType.ToUpperInvariant() switch
        {
            "IMAGE/JPEG" => ".jpg",
            "IMAGE/PNG" => ".png",
            "IMAGE/WEBP" => ".webp",
            "IMAGE/HEIC" => ".heic",
            "VIDEO/MP4" => ".mp4",
            "APPLICATION/PDF" => ".pdf",
            _ => string.Empty
        };
    }

    // ISO base media file (HEIF, MP4): a box size (4 bytes), the "ftyp" box type and the major brand.
    private static bool IsFileType(ReadOnlySpan<byte> content) =>
        content.Length >= CompatibleBrandsOffset && content[4..8].SequenceEqual(FileTypeBox);

    private static ReadOnlySpan<byte> MajorBrand(ReadOnlySpan<byte> content) =>
        content.Slice(MajorBrandOffset, BrandLength);

    private static bool IsHeic(ReadOnlySpan<byte> content)
    {
        var majorBrand = MajorBrand(content);

        if (IsOneOf(majorBrand, HeicBrands))
        {
            return true;
        }

        if (!IsOneOf(majorBrand, GenericHeifBrands))
        {
            return false;
        }

        // Compatible brands follow the minor version up to the end of the ftyp box, limited to the read header.
        var boxSize = BinaryPrimitives.ReadUInt32BigEndian(content[..4]);
        var end = (int)Math.Min(boxSize, (uint)content.Length);
        var hasHeicBrand = false;

        for (var offset = CompatibleBrandsOffset; offset + BrandLength <= end; offset += BrandLength)
        {
            var brand = content.Slice(offset, BrandLength);

            if (IsOneOf(brand, AvifBrands))
            {
                return false;
            }

            hasHeicBrand |= IsOneOf(brand, HeicBrands);
        }

        return hasHeicBrand;
    }

    private static bool IsOneOf(ReadOnlySpan<byte> brand, byte[][] brands)
    {
        foreach (var known in brands)
        {
            if (brand.SequenceEqual(known))
            {
                return true;
            }
        }

        return false;
    }
}
