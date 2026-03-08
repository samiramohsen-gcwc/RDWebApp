using App.Domain.Entities;
using App.Domain.Entities.Auditing;
using App.Domain.Repositories;
using Template.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Template.Domain.Extensions
{
    public static class RepositoryExtensions
    {
        public static string GetNewCode<TEntity, TPrimaryKey>(this IRepository<TEntity, TPrimaryKey> repository, string prefix = "", string format = "D5")
            where TEntity : class, IEntity<TPrimaryKey>, IHasUniqueCode, IHasCreationTime
            where TPrimaryKey : struct
        {
            var lastRecord = repository.GetAll().OrderByDescending(u => u.CreationTime).FirstOrDefault();
            int current = lastRecord != null
                ? (int.TryParse(Regex.Replace(lastRecord.Code ?? "", "[^0-9]", ""), out int value) ? value : 0)
                : 0;
            int next = current + 1;
            string code = "";

            while (true)
            {
                if (!string.IsNullOrEmpty(prefix))
                    code = $"{prefix}{next.ToString(format)}";
                else
                    code = $"{next.ToString(format)}";
                if (repository.IsCodeExist(code, null))
                    next++;
                else
                    return code;
            }
            
        }
        public static bool IsCodeExist<TEntity, TPrimaryKey>(this IRepository<TEntity, TPrimaryKey> repository, string code, TPrimaryKey? id)
            where TEntity : class, IEntity<TPrimaryKey>, IHasUniqueCode
            where TPrimaryKey : struct
        {
            return repository.GetAll().Any(l => l.Code == code && !l.Id.Equals(id));
        }


        public static bool IsNameExist<TEntity, TPrimaryKey>(this IRepository<TEntity, TPrimaryKey> repository, string name)
            where TEntity : class, IEntity<TPrimaryKey>, IHasUniqueName
            where TPrimaryKey : struct
        {
            return repository.GetAll().Any(i => i.Name == name);
        }

    }
}
