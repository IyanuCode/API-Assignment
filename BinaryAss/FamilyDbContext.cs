using Microsoft.EntityFrameworkCore;

namespace BinarryAss.EntityFramwork
{
    public class FamilyDbContext : DbContext
    {
        // Constructor that accepts DbContextOptions
        public FamilyDbContext(DbContextOptions<FamilyDbContext> options)
            : base(options)
        {
        }

        // DbSet representing the Families table
        public DbSet<Family> Families { get; set; } = null!;

        // Optional: override OnModelCreating if you need further configuration
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Example: configure table name or constraints
            modelBuilder.Entity<Family>()
                        .ToTable("Families")
                        .HasKey(f => f.Id);

            modelBuilder.Entity<Family>()
                        .Property(f => f.Name)
                        .IsRequired()
                        .HasMaxLength(100);

            modelBuilder.Entity<Family>()
                        .Property(f => f.age)
                        .IsRequired();
        }
    }
}
