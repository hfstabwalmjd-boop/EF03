using EF03.OnlinLearningPlatform.Configurations;
using EF03.OnlinLearningPlatform.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF03.OnlinLearningPlatform.Data
{
    public class LearningContext : DbContext
    {
        public DbSet<Instructor> Instructors { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=OnlineLearningDB;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(
                new InstructorConfiguration());

            modelBuilder.ApplyConfiguration(
                new CategoryConfiguration());

            modelBuilder.ApplyConfiguration(
                new CourseConfiguration());

            modelBuilder.ApplyConfiguration(
                new StudentConfiguration());

            modelBuilder.ApplyConfiguration(
                new EnrollmentConfiguration());
        }
    }
}
