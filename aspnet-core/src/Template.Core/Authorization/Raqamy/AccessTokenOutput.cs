using System;
using System.Collections.Generic;

namespace Template.Authorization.Raqamy
{
    public class AccessTokenOutput
    {
        public string AccessToken { get; set; }
        public DateTime ExpiryDate { get; set; }
        public List<string> AuthorizedModules { get; set; }
    }
}
