using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.Dto
{
    public class Placeholders
    {
        public Dictionary<string, string> DocPlaceholders { get; set; }
        public Placeholders()
        {
            DocPlaceholders = new Dictionary<string, string>();
        }
    }
}
