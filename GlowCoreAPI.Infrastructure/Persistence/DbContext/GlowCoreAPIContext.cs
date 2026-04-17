

using GlowCoreAPI.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;


namespace GlowCoreAPI.Infrastructure.Persistence
{
    
    public partial class GlowCoreAPIContext : DbContext
    {
        public GlowCoreAPIContext( DbContextOptions dbContextOptions)
            : base(dbContextOptions)
        {
        }

        ////The identity constructor
        ////this allow us to paas in a connection that alrady has the Azure token.
        //public GlowCoreAPIContext(DbConnection existingConnection, bool contextOwnsConnection)
        //    : base(existingConnection, contextOwnsConnection)
        //{
        //    // recommended for azure sql to avoid  overhead
        //  //  Database.SetInitializer<GlowCoreAPIContext>(null);
        //}

        DbSet<SubjectivityHeadEntity> SubjectivityHead { get; set; }
        DbSet<SubjectivityEntity> Subjectivity { get; set; }
        DbSet<SubjectivityHistoryEntity> SubjectivityHistory { get; set; }
        DbSet<SubjectivityViewEntity> subjectivityView { get; set; }
       
        DbSet<SubjectivityHistoryViewEntity> subjectivityHistoryView { get; set; }
       
        DbSet<TenantEntity> tenantEntities { get; set; }

       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<SubjectivityHistoryViewEntity>().HasKey(t => new { t.LinkedId });
            modelBuilder.Entity<SubjectivityEntity>()
                  .ToTable(tb => tb.UseSqlOutputClause(false));

        }
    }
}
