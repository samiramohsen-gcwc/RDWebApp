using Microsoft.AspNetCore.Hosting;
using System.Collections.Generic;
using System.IO;
using Telerik.Reporting;

namespace Template.Reporting
{
    public class ReportingManager : TemplateServiceBase, IReportingManager
    {
        private readonly IWebHostEnvironment _hostingEnvironment;

        public ReportingManager(IWebHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
        }
        public byte[] GetReport(string reportName, Dictionary<string, object> parameters, string format)
        {
            var reportPackager = new ReportPackager();
            var basePath = Path.Combine(_hostingEnvironment.WebRootPath, "reports", reportName);
            using (var sourceStream = File.OpenRead(basePath))
            {
                var report = (Report)reportPackager.UnpackageDocument(sourceStream);

                foreach (var parameter in report.ReportParameters)
                {
                    parameter.Value = parameters.TryGetValue(parameter.Name, out object value) ? value : "";
                }

                var reportProcessor = new Telerik.Reporting.Processing.ReportProcessor();
                InstanceReportSource instanceReportSource = new InstanceReportSource();
                instanceReportSource.ReportDocument = report;
                var result = reportProcessor.RenderReport(format, instanceReportSource, null);

                return result.DocumentBytes;
            }
        }
    }
}
