using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.Models.DocumentEditor
{
    public class SpellCheckJsonData
    {
        public int LanguageID { get; set; }
        public string TexttoCheck { get; set; }
        public bool CheckSpelling { get; set; }
        public bool CheckSuggestion { get; set; }
        public bool AddWord { get; set; }

    }
    public class UploadDocument
    {
        public string DocumentName { get; set; }
    }

    public class ExportData
    {
        public string FileName { get; set; }
        public string DocumentData { get; set; }
    }

    public class CustomParameter
    {
        public string Content { get; set; }
        public string Type { get; set; }
    }
    public class CustomRestrictParameter
    {
        public string PasswordBase64 { get; set; }
        public string SaltBase64 { get; set; }
        public int SpinCount { get; set; }
    }
    public class SaveParameter
    {
        public string Content { get; set; }
        public string FileName { get; set; }
    }

    public class DataToMerge
    {
        public string[] fieldNames { get; set; }
        public string[] fieldValues { get; set; }
    }
}
