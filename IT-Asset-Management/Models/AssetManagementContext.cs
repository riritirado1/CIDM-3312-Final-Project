using Microsoft.EntityFrameworkCore;

namespace IT_Asset_Management.Models
{
    public class AssetManagementContext : DbContext
    {
        public AssetManagementContext(DbContextOptions<AssetManagementContext> options) : base(options)
        {
        }
        
        public DbSet<Asset> Assets => Set<Asset>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Assignment> Assignments => Set<Assignment>();
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Asset-Assignment relationship
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Asset)
                .WithMany(asset => asset.Assignments)
                .HasForeignKey(a => a.AssetId);
                
            // Configure Employee-Assignment relationship
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Employee)
                .WithMany(e => e.Assignments)
                .HasForeignKey(a => a.EmployeeId);
                
            // Configure Employee self-referencing relationship
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Manager)
                .WithMany(m => m.Subordinates)
                .HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
                
            // Seed data
            SeedData.Initialize(modelBuilder);
        }
    }
}