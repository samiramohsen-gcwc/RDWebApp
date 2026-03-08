using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.Domain
{
    /// <summary>
    /// An entity can implement this interface if <see cref="Code"/> of this entity must be stored.
    /// <see cref="Code"/> is automatically Generated <see cref="Entity"/> to database.
    /// </summary>
    public interface IHasUniqueCode
    {
        /// <summary>
        /// Code of this entity.
        /// </summary>
        string Code { get; set; }
    }
}
