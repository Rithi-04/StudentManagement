using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace StudentManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Define your tables
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Subject> Subjects { get; set; }

        public DbSet<User> Users { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. One-to-One: Student and Address
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Address)
                .WithOne()
                .HasForeignKey<Student>(s => s.AddressID); // AddressID is the FK in Student table

            // 2. One-to-One: Teacher and Address
            modelBuilder.Entity<Teacher>()
                .HasOne(t => t.Address)
                .WithOne()
                .HasForeignKey<Teacher>(t => t.AddressID); // AddressID is the FK in Teacher table

            // 3. One-to-Many: Branch to Students
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Branch)
                .WithMany(b => b.Students)
                .HasForeignKey(s => s.BranchID);

            // 4. One-to-Many: Branch to Teachers
            modelBuilder.Entity<Teacher>()
                .HasOne(t => t.Branch)
                .WithMany(b => b.Teachers)
                .HasForeignKey(t => t.BranchID);

            // 5. Many-to-Many: Student and Course
            modelBuilder.Entity<Student>()
                .HasMany(s => s.Courses)
                .WithMany(c => c.students);

            // 6. Many-to-Many: Teacher and Subject
            modelBuilder.Entity<Teacher>()
                .HasMany(t => t.Subjects)
                .WithMany(s => s.Teachers);

            base.OnModelCreating(modelBuilder);
        }
    }
}