// @ClaudeCode: touch here - shared upload rules (JPG/PNG only, size and count limits)
namespace inventory.cars.site.Services
{
    public static class ImageFileRules
    {
        public const int MaxImagesPerSection = 5;
        public const long MaxFileBytes = 5 * 1024 * 1024;

        private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];
        private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

        /// <summary>Reads the file header and returns ".jpg" or ".png"; null when it is neither.</summary>
        public static string? GetImageExtension(IFormFile file)
        {
            Span<byte> header = stackalloc byte[8];
            using var stream = file.OpenReadStream();
            var read = stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);

            if (read >= PngSignature.Length && header[..PngSignature.Length].SequenceEqual(PngSignature))
            {
                return ".png";
            }

            if (read >= JpegSignature.Length && header[..JpegSignature.Length].SequenceEqual(JpegSignature))
            {
                return ".jpg";
            }

            return null;
        }
    }
}
