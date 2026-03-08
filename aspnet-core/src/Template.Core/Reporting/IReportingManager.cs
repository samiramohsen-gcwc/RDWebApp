using App.Dependency;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.Reporting
{
    public interface IReportingManager: ITransientDependency
    {
        byte[] GetReport(string reportName, Dictionary<string, object> parameters, string format);
    }
}
