using App.Dependency;
using App.Web.Models;
using Template.Dto;
using Template.Net.MimeTypes;
using Template.Reporting;
using Template.Reporting.Dto;
using Template.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using Telerik.Reporting.Services;
using Telerik.Reporting.Services.AspNetCore;

namespace Template.Web.Host.Controllers
{
    [DontWrapResult]
    [IgnoreAntiforgeryToken]
    [ApiExplorerSettings(IgnoreApi = true)]
    [Route("api/reports")]
    public class ReportsController : ReportsControllerBase, ITransientDependency
    {
        private readonly IReportingManager _reportingManager;
        private readonly IAppFolders _appFolders;
        private readonly ITempFileCacheManager _tempFileCacheManager;

        public ReportsController(
            IReportServiceConfiguration reportServiceConfiguration,
            IReportingManager reportingManager,
            IAppFolders appFolders, 
            ITempFileCacheManager tempFileCacheManager) : base(reportServiceConfiguration)
        {
            _reportingManager = reportingManager;
            _appFolders = appFolders;
            _tempFileCacheManager = tempFileCacheManager;
        }

        protected override HttpStatusCode SendMailMessage(MailMessage mailMessage)
        {
            throw new System.NotImplementedException("This method should be implemented in order to send mail messages");

            //using (var smtpClient = new SmtpClient("smtp01.mycompany.com", 25))
            //{
            //    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            //    smtpClient.EnableSsl = false;

            //    smtpClient.Send(mailMessage);
            //}
            //return HttpStatusCode.OK;
        }
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);
        }
        [HttpPost]
        [Route("download")]
        [ApiExplorerSettings(IgnoreApi = false)]
        public FileDto Download([FromBody]DownloadReportInputDto input)
        {
            var report = _reportingManager.GetReport(input.ReportName, input.Parameters, input.Format);
            var fileName = $"{Path.GetFileNameWithoutExtension(input.ReportName)}-{DateTime.Now.ToString("yyyyMMdd")}.{input.Format}";

            var pdfFileDto = new FileDto(fileName, MimeTypeNames.ApplicationPdf);

            _tempFileCacheManager.SetFile(pdfFileDto.FileToken, report);

            return pdfFileDto;
        }
    }
}
