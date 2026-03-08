using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.Reporting.Dto
{
    public class DownloadReportInputDto
    {
        public string ReportName { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
        public string Format { get; set; }
    }
}
