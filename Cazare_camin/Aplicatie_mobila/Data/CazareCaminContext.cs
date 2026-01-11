using Cazare_camin.Models;
using Microsoft.EntityFrameworkCore;

namespace Cazare_camin.Data
{
    public class CazareCaminContext : DbContext
    {
        public CazareCaminContext(DbContextOptions<CazareCaminContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; } = default!;
        public DbSet<Camin> Camine { get; set; } = default!;
        public DbSet<Camera> Camere { get; set; } = default!;
        public DbSet<Aplicare> Aplicari { get; set; } = default!;
        public DbSet<Alocare> Alocari { get; set; } = default!;
        public DbSet<Plata> Plati { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Camin primary key to use identity
            modelBuilder.Entity<Camin>()
                .Property(c => c.CaminId)
                .UseIdentityColumn();

            modelBuilder.Entity<Camera>()
                .HasOne(c => c.Camin)
                .WithMany(ca => ca.Camere)
                .HasForeignKey(c => c.CaminId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Aplicare>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Aplicari)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Aplicare>()
                .HasOne(a => a.PreferintaCamin)
                .WithMany(c => c.AplicariPreferinta)
                .HasForeignKey(a => a.PreferintaCaminId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Aplicare>()
                .HasOne(a => a.Alocare)
                .WithOne(al => al.Aplicare)
                .HasForeignKey<Alocare>(al => al.AplicareId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Alocare>()
                .HasIndex(al => al.AplicareId)
                .IsUnique();

            modelBuilder.Entity<Alocare>()
                .HasOne(al => al.Student)
                .WithMany(s => s.Alocari)
                .HasForeignKey(al => al.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Alocare>()
                .HasOne(al => al.Camera)
                .WithMany(c => c.Alocari)
                .HasForeignKey(al => al.CameraId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Plata>()
                .HasOne(p => p.Alocare)
                .WithMany(al => al.Plati)
                .HasForeignKey(p => p.AlocareId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
