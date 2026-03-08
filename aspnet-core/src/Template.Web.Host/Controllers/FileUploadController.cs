using App.Auditing;
using App.IO.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Template.Controllers;
using Template.Dto;
using Template.Storage;
using Template.Web.Host.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Template.Web.Host.Controllers
{
    public class FileUploadController : TemplateControllerBase
    {
        private readonly ITempFileCacheManager _tempFileCacheManager;
        public FileUploadController(ITempFileCacheManager tempFileCacheManager)
        {
            _tempFileCacheManager = tempFileCacheManager;
        }

        [HttpPost]
        [DisableAuditing]
        [Route("/api/services/Utils/UploadFile")]
        public async Task<List<string>> UploadFile(IFormFile[] Files)
        {
            var filesTokens = new List<string>();
            foreach (var file in Files)
            {
                byte[] fileBytes;
                using (var stream = file.OpenReadStream())
                {
                    fileBytes = stream.GetAllBytes();
                }

                var fileToken = Guid.NewGuid().ToString();
                _tempFileCacheManager.SetFile(fileToken, fileBytes);
                filesTokens.Add(fileToken);
            }
            return filesTokens;
        }

        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                   + "_"
                   + Guid.NewGuid().ToString().Substring(0, 4)
                   + Path.GetExtension(fileName);
        }
    }
}
