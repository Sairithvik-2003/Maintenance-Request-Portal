using Maintenance_Request_App.Models;
using Microsoft.EntityFrameworkCore;

namespace Maintenance_Request_App.Data
{
    public class MaintenanceRequestDbContext : DbContext
    {
        // DbSet properties for each model
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }
        public DbSet<WorkNote> WorkNotes { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }

        public MaintenanceRequestDbContext(DbContextOptions<MaintenanceRequestDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table names
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Category>().ToTable("Categories");
            modelBuilder.Entity<MaintenanceRequest>().ToTable("MaintenanceRequests");
            modelBuilder.Entity<WorkNote>().ToTable("WorkNotes");
            modelBuilder.Entity<Feedback>().ToTable("Feedbacks");

            // Relationships and constraints

            // User → MaintenanceRequests (Resident)
            modelBuilder.Entity<MaintenanceRequest>()
                .HasOne(m => m.Resident)
                .WithMany(u => u.MaintenanceRequests)
                .HasForeignKey(m => m.ResidentId)
                .OnDelete(DeleteBehavior.Restrict);

            // User → WorkNotes (Staff)
            modelBuilder.Entity<WorkNote>()
                .HasOne(w => w.Staff)
                .WithMany(u => u.WorkNotes)
                .HasForeignKey(w => w.StaffId)
                .OnDelete(DeleteBehavior.Restrict);

            // User → Feedbacks (Resident)
            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.Resident)
                .WithMany(u => u.Feedbacks)
                .HasForeignKey(f => f.ResidentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Category → MaintenanceRequests
            //modelBuilder.Entity<MaintenanceRequest>()
            //    .HasOne(m => m.Category)
            //    .WithMany(c => c.MaintenanceRequests)
            //    .HasForeignKey(m => m.CategoryId)
            //    .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<MaintenanceRequest>()
            .HasOne(m => m.Category)
            .WithMany(c => c.MaintenanceRequests)
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.SetNull); //  Keep requests even if category is removed


            // MaintenanceRequest → WorkNotes
            modelBuilder.Entity<WorkNote>()
                .HasOne(w => w.Request)
                .WithMany(r => r.WorkNotes)
                .HasForeignKey(w => w.RequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // MaintenanceRequest → Feedback (One-to-One)
            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.Request)
                .WithOne(r => r.Feedback)
                .HasForeignKey<Feedback>(f => f.RequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // MaintenanceRequest → AssignedStaff (optional)
            modelBuilder.Entity<MaintenanceRequest>()
                .HasOne(m => m.AssignedStaff)
                .WithMany()
                .HasForeignKey(m => m.AssignedTo)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}






