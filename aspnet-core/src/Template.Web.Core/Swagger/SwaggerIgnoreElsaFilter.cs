using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;

namespace Template.Swagger
{
    public class SwaggerIgnoreElsaFilter  : IDocumentFilter
    {
        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            var paths = swaggerDoc.Paths.Where(u => u.Key.StartsWith("/v1"));
            foreach (var item in paths)
                swaggerDoc.Paths.Remove(item.Key);
        }
    }
}
