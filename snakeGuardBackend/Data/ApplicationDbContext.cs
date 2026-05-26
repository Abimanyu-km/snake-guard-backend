using Microsoft.EntityFrameworkCore;
using snakeGuardBackend.Models;

namespace snakeGuardBackend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TblAuth> tbl_auth { get; set; }

        public DbSet<TblCatcherDoc> tbl_catcher_doc { get; set; }

        public DbSet<TblHospitalDtl> tbl_hospital_dtl { get; set; }

        public DbSet<TblRescue> tbl_rescue { get; set; }

        public DbSet<TblCatcherStatus> tbl_catcher_status { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Hospital precision fix
            modelBuilder.Entity<TblHospitalDtl>()
                .Property(x => x.lat)
                .HasColumnType("decimal(18,10)");

            modelBuilder.Entity<TblHospitalDtl>()
                .Property(x => x.@long)
                .HasColumnType("decimal(18,10)");

            // ✅ CatcherStatus precision fix (IMPORTANT)
            modelBuilder.Entity<TblCatcherStatus>()
                .Property(x => x.lat)
                .HasColumnType("decimal(18,10)");

            modelBuilder.Entity<TblCatcherStatus>()
                .Property(x => x.@long)
                .HasColumnType("decimal(18,10)");
        }
    }
}