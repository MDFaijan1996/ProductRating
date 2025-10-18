using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;


namespace ProductRating.Utility.Helper
{
    public static class ImageResizeHelper
    {
        public static async Task ResizeImageAsync(IFormFile file, string savePath, int width, int height)
        {
            using (var stream = file.OpenReadStream())
            using (var image = await Image.LoadAsync(stream))
            {
                if (image.Width > width || image.Height > height)
                {
                    image.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Size = new Size(width, height),
                        Mode = ResizeMode.Max // Maintain aspect ratio
                    }));
                }

                // Save to path (format will be inferred from extension)
                await image.SaveAsync(savePath);
            }
        }

        public static async Task ResizeImageAsync(string path, int width, int height)
        {
            using (var image = await Image.LoadAsync(path))
            {
                if (image.Width > width || image.Height > height)
                {
                    image.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Size = new Size(width, height),
                        Mode = ResizeMode.Max
                    }));
                }

                await image.SaveAsync(path); // Overwrite original
            }
        }
    }
}
