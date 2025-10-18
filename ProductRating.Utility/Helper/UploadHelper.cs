using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Utility.Helper
{
    public class UploadResponse
    {
        public bool Status { get; set; }
        public string FileName { get; set; }
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class UploadHelper
    {
        private readonly IWebHostEnvironment _env;
        private int ResizeHeight = 0;
        private int ResizeWidth = 0;

        public UploadHelper(IWebHostEnvironment env, IConfiguration _config)
        {
            _env = env;
            ResizeHeight = Int32.Parse(_config .GetValue<string>("ImageOption:UploadedImageHeight"));
            ResizeWidth = Int32.Parse(_config.GetValue<string>("ImageOption:UploadedImageWidth"));

        }

        public static string GetNewFileName()
        {
            return Guid.NewGuid().ToString();
        }

        public async Task<UploadResponse> UploadFileAsync(IFormFile file, string destination, string[] allowedExtensions, string oldFileName = "", bool resize = true, int resizeWidth = 300, int resizeHeight = 300)
        {
            var imageExt = new[] { ".jpg", ".gif", ".png" };
            var response = new UploadResponse { Status = false, ErrorCode = 999, ErrorMessage = "Unknown" };

            if (file == null || file.Length == 0)
            {
                response.ErrorCode = 101;
                response.ErrorMessage = "No file uploaded.";
                return response;
            }

            var fileExt = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(fileExt))
            {
                response.ErrorCode = 102;
                response.ErrorMessage = "Invalid file type.";
                return response;
            }

            var fileName = string.IsNullOrEmpty(oldFileName) ? GetNewFileName() + fileExt : oldFileName;
            var uploadDir = Path.Combine(_env.WebRootPath, destination.TrimStart('~', '/').Replace("/", Path.DirectorySeparatorChar.ToString()));
            var filePath = Path.Combine(uploadDir, fileName);

            try
            {
                if (!Directory.Exists(uploadDir))
                    Directory.CreateDirectory(uploadDir);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                // Optional: Resize if image
                if (imageExt.Contains(fileExt) && resize)
                {
                     await ImageResizeHelper.ResizeImageAsync(filePath, ResizeWidth,resizeHeight);
                }

                response.Status = true;
                response.FileName = fileName;
            }
            catch (Exception ex)
            {
                response.ErrorCode = 501;
                response.ErrorMessage = ex.Message;
            }

            return response;
        }
    }
}
