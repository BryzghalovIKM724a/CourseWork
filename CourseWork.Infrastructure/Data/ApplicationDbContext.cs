using CourseWork.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourseWork.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Device> Devices { get; set; }

        public DbSet<NoiseMeasurement> NoiseMeasurements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<NoiseMeasurement>()
                .HasOne(m => m.Device)
                .WithMany()
                .HasForeignKey(m => m.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}