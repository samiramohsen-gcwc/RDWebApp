using App.IdentityServer4vNext;
using App.Zero.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using Template.Authorization.Roles;
using Template.Authorization.Users;
using Template.EmployeeAssetsRecord;
using Template.MultiTenancy;
using Template.Organizations;
using Template.Storage;


namespace Template.EntityFrameworkCore
{
    public class TemplateDbContext : AppZeroDbContext<Tenant, Role, User, TemplateDbContext>, IAppPersistedGrantDbContext
    {
        public virtual DbSet<OrganizationUnitExtended> OrganizationUnitsExtended { get; set; }
        public virtual DbSet<BinaryObject> BinaryObjects { get; set; }
        public virtual DbSet<PersistedGrantEntity> PersistedGrants { get; set; }
        public virtual DbSet<RecentPassword> RecentPasswords { get; set; }

        public virtual DbSet<Asset> Assets { get; set; }

        public virtual DbSet<AssetAssignment> AssetsAssignments { get; set; }
        public virtual DbSet<AssetAttribute> AssetsAttributes { get; set; }
        public virtual DbSet<AssetAttributeValue>   AssetAttributeValues { get; set; }
        public virtual DbSet<AssetModel> AssetsModel { get; set; }
        public virtual DbSet<AssetRequest> AssetsRequests { get; set; }
        public virtual DbSet<AssetSource> AssetsSources { get; set; }
        public virtual DbSet<AssetType> AssetTypes { get; set; }

        public TemplateDbContext(DbContextOptions<TemplateDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<BinaryObject>(b =>
            {
                b.HasIndex(e => new { e.TenantId });
            });

            modelBuilder.ConfigurePersistedGrantEntity();
            modelBuilder.ChangeAppTablePrefix<Tenant, Role, User>("");

            modelBuilder.Entity<AssetType>()
            .HasMany(s => s.AssetModels)
            .WithOne(a => a.AssetType)
            .OnDelete(DeleteBehavior.NoAction);
            
        }
    }
}
