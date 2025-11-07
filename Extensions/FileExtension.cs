using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Yeni_Porto_Demo.Extensions
{
    public static class FileExtension
    {
        public static bool IsImage(this IFormFile file)
        {
            if (!file.ContentType.StartsWith("image/")) return false;

            string ext = Path.GetExtension(file.FileName).ToLower();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif" || ext == ".jfif";
        }
        public static bool IsCV(this IFormFile file)
        {
            return file.ContentType == "application/pdf" ||
                file.ContentType == "application/doc" ||
                file.ContentType == "application/docx" ||
                file.ContentType == "application/pptx";
        }

        public async static Task<string> SaveAsync(this IFormFile file, string root, string folder)
        {
            string path = Path.Combine(root, folder);
            string fileName = Path.Combine(Guid.NewGuid().ToString() + Path.GetFileName(file.FileName));
            string resultPath = Path.Combine(path, fileName);
            using (FileStream filestream = new FileStream(resultPath, FileMode.Create))
            {
                await file.CopyToAsync(filestream);
            }
            return fileName;
        }

        public static void Delete(string root, string folder, string filename)
        {
            if (string.IsNullOrEmpty(filename)) return;
            string safeFileName = Path.GetFileName(filename);
            string path = Path.Combine(root, folder, safeFileName);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}