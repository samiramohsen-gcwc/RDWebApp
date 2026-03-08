using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.Domain
{
    /// <summary>
    /// An entity can implement this interface if <see cref="Name"/> of this entity must be stored.
    /// <see cref="Name"/> is automatically Generated <see cref="Entity"/> to database.
    /// </summary>
    public interface IHasUniqueName
    {
        /// <summary>
        /// Name of this entity.
        /// </summary>
        string Name { get; set; }
    }
}
