using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.Authentication.External
{
    public class ClaimKeyValue
    {
        public string Type { get; set; }
        public string Value { get; set; }
        public ClaimKeyValue(string type, string value)
        {
            Type = type;
            Value = value;
        }
    }
}
