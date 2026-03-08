using Template.Configuration;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using Telerik.Reporting.Cache.File;
using Telerik.Reporting.Services;

namespace Template.Reporting
{
    public class AppReportServiceConfiguration : ReportServiceConfiguration
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        public AppReportServiceConfiguration(IWebHostEnvironment env)
        {
            _hostingEnvironment = env;
            ReportingEngineConfiguration = env.GetAppConfiguration();
            HostAppId = "GCWC R&D";
            Storage = new FileStorage();
            ReportSourceResolver = new TypeReportSourceResolver()
                               .AddFallbackResolver(new UriReportSourceResolver(
                                   Path.Combine(_hostingEnvironment.WebRootPath, "reports")));
        }
    }
}
