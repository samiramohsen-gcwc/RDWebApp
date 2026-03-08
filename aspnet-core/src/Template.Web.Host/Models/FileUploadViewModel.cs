using Microsoft.AspNetCore.Http;

namespace Template.Web.Host.Models
{
    public class FileUploadViewModel
    {
        public long RequestId { get; set; }
        public long StepId { get; set; }
        public string DocumentName { get; set; }
        public IFormFile File { get; set; }
    }
}
