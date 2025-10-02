using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Helper.savefile
{
    public class SaveFile : ISaveFile
    {

        private readonly IWebHostEnvironment webHostEnvironment;

        public SaveFile(IWebHostEnvironment webHostEnvironment)
        {
            this.webHostEnvironment = webHostEnvironment;
        }

        public async Task<string> SaveFileAsync(string folderName, IFormFile file)
        {
            string filePath;
            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, $"Documents\\{folderName}");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var s = file.FileName.Split('.');

            string fileName = Guid.NewGuid().ToString("N") + "." + s[^1];

            filePath = Path.Combine(uploadsFolder, fileName);

            using (Stream fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            Console.WriteLine($"File Path: /Documents/{folderName}/{fileName}");

            return $"/Documents/{folderName}/{fileName}";
        }

        public async Task<string> GetFileAsync(string filePath)
        {
            // Check if the file exists
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found.", filePath);
            }

            // Read the file content asynchronously
            try
            {
                return await File.ReadAllTextAsync(filePath);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while reading the file: {FilePath}", filePath);
                throw; // Rethrow the exception to be handled by the calling code
            }
        }


    }
}

