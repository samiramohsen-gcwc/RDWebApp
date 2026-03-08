using System.Collections.Generic;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Template.Web.Authentication.JwtBearer
{
    public class AsyncJwtBearerOptions : JwtBearerOptions
    {
        public readonly List<IAsyncSecurityTokenValidator> AsyncSecurityTokenValidators;

        private readonly AsyncJwtSecurityTokenHandler _defaultAsyncHandler = new AsyncJwtSecurityTokenHandler();

        public AsyncJwtBearerOptions()
        {
            AsyncSecurityTokenValidators = new List<IAsyncSecurityTokenValidator>() { _defaultAsyncHandler };
        }
    }

}
