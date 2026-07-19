using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using InsuranceManagementSystem.Models;

namespace InsuranceManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Policy> Policies { get; set; }
        public DbSet<PolicyRecord> PolicyRecords { get; set; }
        public DbSet<Question> Questions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure Customer One-to-One with ApplicationUser
            builder.Entity<Customer>()
                .HasOne(c => c.User)
                .WithOne()
                .HasForeignKey<Customer>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Category to Policy One-to-Many
            builder.Entity<Policy>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Policies)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Customer to PolicyRecord One-to-Many (Cascade)
            builder.Entity<PolicyRecord>()
                .HasOne(pr => pr.Customer)
                .WithMany(c => c.PolicyRecords)
                .HasForeignKey(pr => pr.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Policy to PolicyRecord One-to-Many (Restrict to avoid multiple cascade paths)
            builder.Entity<PolicyRecord>()
                .HasOne(pr => pr.Policy)
                .WithMany(p => p.PolicyRecords)
                .HasForeignKey(pr => pr.PolicyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Customer to Question One-to-Many
            builder.Entity<Question>()
                .HasOne(q => q.Customer)
                .WithMany(c => c.Questions)
                .HasForeignKey(q => q.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
