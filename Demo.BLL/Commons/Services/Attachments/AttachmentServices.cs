using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Demo.BLL.Commons.Services.Attachments
{
    public class AttachmentServices : IAttachmentServices
    {

        public readonly List<string> _allowedExtention = new () {".png" , ".jpg", ".jpeg" };

        public const int _allowedMaxSize = 2_097_152;


        public async Task<string?> UploadAsync(IFormFile file, string folderName)
        {
            var extenstion = Path.GetExtension(file.FileName).ToLower(); // تحويل الامتداد لصغير لضمان المطابقة

            if (!_allowedExtention.Contains(extenstion))
                return null;

            if (file.Length > _allowedMaxSize)
                return null;

            // تحسين مسار المجلد ليعمل على كل الأنظمة
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", folderName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{extenstion}";
            var filePath = Path.Combine(folderPath, fileName);

            // التعديل الجوهري: إضافة using لغلق الملف بعد الرفع
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return fileName;
        }


        public bool Delete(string filePath)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
            return  false;
        }

        
    }
}
