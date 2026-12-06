using EF03.OnlinLearningPlatform.Data;
using EF03.OnlinLearningPlatform.Enums;
using EF03.OnlinLearningPlatform.Operations;

namespace EF03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Main
            using (LearningContext context = new LearningContext())
            {
                
                SeedData.Seed(context);

                Console.WriteLine("\n========== CREATE ==========");

                CourseOperations.AddInstructor(context);

                CourseOperations.AddCourse(context, 4, 1);

                if (context.Students.Any(s => s.Email == "hana@gmail.com" || s.Email == "youssef@gmail.com" || s.Email == "laila@gmail.com"))
                {
                    Console.WriteLine("These students already exist.");
                    return;
                }
                CourseOperations.AddSeveralStudents(context);

                var newStudent = context.Students
                    .FirstOrDefault(s => s.Email == "hana@gmail.com");

                var newCourse = context.Courses
                    .FirstOrDefault(c =>
                        c.Title == "Entity Framework Core");

                if (newStudent != null && newCourse != null)
                {
                    CourseOperations.EnrollStudent(
                        context,
                        newStudent.Id,
                        newCourse.Id);

                    CourseOperations.EnrollStudent(
                        context,
                        newStudent.Id,
                        newCourse.Id);
                }

                Console.WriteLine("\n========== READ ==========");

                CourseOperations.FindCourse(context, 1);

                CourseOperations.FilterCourses(context, 400, 1000);

                CourseOperations.ShowCategories(context, 1);

                CourseOperations.ShowCourseRoster(context, 1);

                Console.WriteLine("\n========== UPDATE ==========");

                CourseOperations.ChangePrice(context, 1, 900);

                CourseOperations.UpdateProgress(
                    context, 1, 1, 100);

                if (newCourse != null)
                {
                    CourseOperations.PublishCourse(
                        context, newCourse.Id);
                }

                Console.WriteLine("\n========== DELETE ==========");

                CourseOperations.Unenroll(context, 1, 1);

                CourseOperations.TryDeleteCategory(context, 1);

                CourseOperations.SafeDeleteCategory(context, 2);

                CourseOperations.DeleteCourse(context, 2);

                Console.WriteLine("\n========== BULK OPERATIONS ==========");

                CourseOperations.BulkPriceRaise(
                    context,
                    CourseLevel.Beginner);

                CourseOperations.BulkDeleteDropped(context);

                Console.WriteLine("\nAll Operations Finished!");
            }

            Console.ReadKey();
            #endregion
        }
    }
}
    
