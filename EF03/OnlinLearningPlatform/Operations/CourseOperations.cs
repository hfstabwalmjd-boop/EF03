using EF03.OnlinLearningPlatform.Data;
using EF03.OnlinLearningPlatform.Enums;
using EF03.OnlinLearningPlatform.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF03.OnlinLearningPlatform.Operations
{
    public class CourseOperations
    {
        // ================= CREATE =================

        // 1. Add Instructor
        public static void AddInstructor(LearningContext context)
        {
            var instructor = new Instructor
            {
                FullName = "Mariam Hassan",
                Email = "mariam@gmail.com",
                Bio = "Software Engineer",
                JoinedDate = DateTime.Now
            };

            context.Instructors.Add(instructor);
            context.SaveChanges();

            Console.WriteLine(
                $"Instructor added. ID = {instructor.Id}");
        }

        // 2. Add Course
        public static void AddCourse(
            LearningContext context,
            int instructorId,
            int categoryId)
        {
            var instructor = context.Instructors
                .Find(instructorId);

            var category = context.Categories
                .Find(categoryId);

            if (instructor == null)
            {
                Console.WriteLine("Instructor not found.");
                return;
            }

            if (category == null)
            {
                Console.WriteLine("Category not found.");
                return;
            }

            var course = new Course
            {
                Title = "Entity Framework Core",
                Description = "Learn EF Core",
                Price = 800,
                Level = CourseLevel.Intermediate,
                IsPublished = false,
                PublishedDate = null,
                InstructorId = instructorId,
                CategoryId = categoryId
            };

            context.Courses.Add(course);
            context.SaveChanges();

            Console.WriteLine(
                $"Course added. ID = {course.Id}");
        }

        // 3. Add Several Students
        public static void AddSeveralStudents(LearningContext context)
        {
            var students = new List<Student>
            {
                new Student
                {
                    FullName = "Hana Ali",
                    Email = "hana@gmail.com",
                    DateOfBirth = new DateTime(2002, 1, 10)
                },
                new Student
                {
                    FullName = "Youssef Ahmed",
                    Email = "youssef@gmail.com",
                    DateOfBirth = new DateTime(2001, 5, 20)
                },
                new Student
                {
                    FullName = "Laila Mohamed",
                    Email = "laila@gmail.com",
                    DateOfBirth = new DateTime(2003, 8, 15)
                }
            };

            context.Students.AddRange(students);
            context.SaveChanges();

            foreach (var student in students)
            {
                Console.WriteLine(
                    $"{student.FullName} - ID: {student.Id}");
            }
        }

        // 4. Enroll Student
        public static void EnrollStudent(
            LearningContext context,
            int studentId,
            int courseId)
        {
            var student = context.Students.Find(studentId);
            var course = context.Courses.Find(courseId);

            if (student == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            if (!course.IsPublished)
            {
                Console.WriteLine(
                    "Enrollment refused: Course is not published.");
                return;
            }

            var exists = context.Enrollments.Any(e =>
                e.StudentId == studentId &&
                e.CourseId == courseId);

            if (exists)
            {
                Console.WriteLine(
                    "Enrollment refused: Student already enrolled.");
                return;
            }

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now,
                Progress = 0,
                Status = EnrollmentStatus.Active,
                FinalGrade = null
            };

            context.Enrollments.Add(enrollment);
            context.SaveChanges();

            Console.WriteLine("Student enrolled successfully.");
        }

        // ================= READ =================

        // 5. Find Course
        public static void FindCourse(LearningContext context, int courseId)
        {
            var course = context.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
            }
            else
            {
                Console.WriteLine(
                    $"Found by ID: {course.Title}");
            }

            var courseByTitle = context.Courses
                .FirstOrDefault(c => c.Title == "C# Basics");

            if (courseByTitle == null)
            {
                Console.WriteLine("Course not found.");
            }
            else
            {
                Console.WriteLine(
                    $"Found by title: {courseByTitle.Title}");
            }
        }

        // 6. Filter Courses
        public static void FilterCourses(
            LearningContext context,
            decimal minPrice,
            decimal maxPrice)
        {
            var courses = context.Courses
                .Where(c => c.Price >= minPrice &&
                            c.Price <= maxPrice)
                .OrderByDescending(c => c.Price)
                .Select(c => new
                {
                    c.Title,
                    c.Level,
                    c.Price
                })
                .ToList();

            foreach (var course in courses)
            {
                Console.WriteLine(
                    $"{course.Title} | {course.Level} | {course.Price}");
            }
        }

        // 7. Sub-Categories
        public static void ShowCategories(
            LearningContext context,
            int categoryId)
        {
            var subCategories = context.Categories
                .Where(c => c.ParentCategoryId == categoryId)
                .ToList();

            Console.WriteLine("Sub-Categories:");

            foreach (var category in subCategories)
            {
                Console.WriteLine(category.Name);
            }

            var topCategories = context.Categories
                .Where(c => c.ParentCategoryId == null)
                .ToList();

            Console.WriteLine("Top-Level Categories:");

            foreach (var category in topCategories)
            {
                Console.WriteLine(category.Name);
            }
        }

        // 8. Course Roster
        public static void ShowCourseRoster(
            LearningContext context,
            int courseId)
        {
            var studentIds = context.Enrollments
                .Where(e => e.CourseId == courseId)
                .Select(e => e.StudentId)
                .ToList();

            var count = studentIds.Count;

            Console.WriteLine(
                $"Number of enrolled students: {count}");

            var students = context.Students
                .Where(s => studentIds.Contains(s.Id))
                .ToList();

            foreach (var student in students)
            {
                Console.WriteLine(student.FullName);
            }
        }

        // ================= UPDATE =================

        // 9. Change Price
        public static void ChangePrice(
            LearningContext context,
            int courseId,
            decimal newPrice)
        {
            if (newPrice < 0)
            {
                Console.WriteLine("Invalid price.");
                return;
            }

            var course = context.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            course.Price = newPrice;

            context.SaveChanges();

            Console.WriteLine("Price updated successfully.");
        }

        // 10. Update Progress
        public static void UpdateProgress(
            LearningContext context,
            int studentId,
            int courseId,
            decimal newProgress)
        {
            if (newProgress < 0 || newProgress > 100)
            {
                Console.WriteLine(
                    "Progress must be between 0 and 100.");
                return;
            }

            var enrollment = context.Enrollments
                .Find(studentId, courseId);

            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found.");
                return;
            }

            enrollment.Progress = newProgress;

            if (newProgress == 100)
            {
                enrollment.Status = EnrollmentStatus.Completed;
            }
            else if (enrollment.Status == EnrollmentStatus.Completed)
            {
                enrollment.Status = EnrollmentStatus.Active;
                enrollment.FinalGrade = null;
            }

            context.SaveChanges();

            Console.WriteLine("Progress updated successfully.");
        }

        // 11. Publish Course
        public static void PublishCourse(
            LearningContext context,
            int courseId)
        {
            var course = context.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            course.IsPublished = true;
            course.PublishedDate = DateTime.Now;

            context.SaveChanges();

            Console.WriteLine("Course published successfully.");
        }

        // ================= DELETE =================

        // 12. Unenroll
        public static void Unenroll(
            LearningContext context,
            int studentId,
            int courseId)
        {
            var enrollment = context.Enrollments
                .Find(studentId, courseId);

            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found.");
                return;
            }

            context.Enrollments.Remove(enrollment);
            context.SaveChanges();

            Console.WriteLine("Student unenrolled successfully.");
        }

        // 13. Delete Category - Try and Catch
        public static void TryDeleteCategory(
            LearningContext context,
            int categoryId)
        {
            var category = context.Categories.Find(categoryId);

            if (category == null)
            {
                Console.WriteLine("Category not found.");
                return;
            }

            context.Categories.Remove(category);

            try
            {
                context.SaveChanges();
                Console.WriteLine("Category deleted.");
            }
            catch (DbUpdateException)
            {
                context.ChangeTracker.Clear();

                Console.WriteLine(
                    "Cannot delete category because it has sub-categories or related courses.");
            }
        }

        // 14. Safe Delete Category
        public static void SafeDeleteCategory(
            LearningContext context,
            int categoryId)
        {
            var category = context.Categories.Find(categoryId);

            if (category == null)
            {
                Console.WriteLine("Category not found.");
                return;
            }

            bool hasSubCategories = context.Categories
                .Any(c => c.ParentCategoryId == categoryId);

            if (hasSubCategories)
            {
                Console.WriteLine(
                    "Cannot delete: Category has sub-categories.");
                return;
            }

            bool hasCourses = context.Courses
                .Any(c => c.CategoryId == categoryId);

            if (hasCourses)
            {
                Console.WriteLine(
                    "Cannot delete: Category has courses.");
                return;
            }

            context.Categories.Remove(category);
            context.SaveChanges();

            Console.WriteLine("Category deleted successfully.");
        }

        // 15. Delete Course
        public static void DeleteCourse(
            LearningContext context,
            int courseId)
        {
            var course = context.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            int beforeCount = context.Enrollments
                .Count(e => e.CourseId == courseId);

            Console.WriteLine(
                $"Enrollments before deletion: {beforeCount}");

            context.Courses.Remove(course);
            context.SaveChanges();

            int afterCount = context.Enrollments
                .Count(e => e.CourseId == courseId);

            Console.WriteLine(
                $"Enrollments after deletion: {afterCount}");

            // Enrollments are removed because the relationship
            // uses DeleteBehavior.Cascade.

            Console.WriteLine("Course deleted successfully.");
        }

        // ================= BULK OPERATIONS =================

        // 16. Bulk Price Raise
        public static void BulkPriceRaise(
            LearningContext context,
            CourseLevel level)
        {
            int affectedRows = context.Courses
                .Where(c => c.IsPublished && c.Level == level)
                .ExecuteUpdate(setters =>
                    setters.SetProperty(
                        c => c.Price,
                        c => c.Price * 1.10m));

            Console.WriteLine(
                $"Courses updated: {affectedRows}");
        }

        // 17. Bulk Delete Dropped Enrollments
        public static void BulkDeleteDropped(
            LearningContext context)
        {
            int affectedRows = context.Enrollments
                .Where(e => e.Status == EnrollmentStatus.Dropped)
                .ExecuteDelete();

            Console.WriteLine(
                $"Dropped enrollments deleted: {affectedRows}");
        }
    }
}
