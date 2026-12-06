using EF03.OnlinLearningPlatform.Enums;
using EF03.OnlinLearningPlatform.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF03.OnlinLearningPlatform.Data
{
    public static class SeedData
    {
        public static void Seed(LearningContext context)
        {
            if (!context.Students.Any())
            {
                context.Students.AddRange(
                    new Student
                    {
                        FullName = "Ali Hassan",
                        Email = "ali@gmail.com",
                        DateOfBirth = new DateTime(2002, 5, 10)
                    },
                    new Student
                    {
                        FullName = "Mona Ahmed",
                        Email = "mona@gmail.com",
                        DateOfBirth = new DateTime(2001, 7, 15)
                    },
                    new Student
                    {
                        FullName = "Omar Samir",
                        Email = "omar@gmail.com",
                        DateOfBirth = new DateTime(2003, 2, 20)
                    },
                    new Student
                    {
                        FullName = "Sara Mohamed",
                        Email = "sara@gmail.com",
                        DateOfBirth = new DateTime(2002, 9, 12)
                    },
                    new Student
                    {
                        FullName = "Nour Ali",
                        Email = "nour@gmail.com",
                        DateOfBirth = new DateTime(2001, 11, 5)
                    }
                );

                context.SaveChanges();
            }

            if (!context.Enrollments.Any())
            {
                var students = context.Students.ToList();

                var enrollments = new List<Enrollment>
                {
                    new Enrollment
                    {
                        StudentId = students[0].Id,
                        CourseId = 1,
                        EnrollmentDate = DateTime.Now,
                        Progress = 40,
                        Status = EnrollmentStatus.Active
                    },
                    new Enrollment
                    {
                        StudentId = students[0].Id,
                        CourseId = 2,
                        EnrollmentDate = DateTime.Now,
                        Progress = 100,
                        Status = EnrollmentStatus.Completed,
                        FinalGrade = 95
                    },
                    new Enrollment
                    {
                        StudentId = students[1].Id,
                        CourseId = 1,
                        EnrollmentDate = DateTime.Now,
                        Progress = 20,
                        Status = EnrollmentStatus.Active
                    },
                    new Enrollment
                    {
                        StudentId = students[1].Id,
                        CourseId = 3,
                        EnrollmentDate = DateTime.Now,
                        Progress = 100,
                        Status = EnrollmentStatus.Completed,
                        FinalGrade = 90
                    },
                    new Enrollment
                    {
                        StudentId = students[2].Id,
                        CourseId = 2,
                        EnrollmentDate = DateTime.Now,
                        Progress = 10,
                        Status = EnrollmentStatus.Dropped
                    },
                    new Enrollment
                    {
                        StudentId = students[2].Id,
                        CourseId = 4,
                        EnrollmentDate = DateTime.Now,
                        Progress = 50,
                        Status = EnrollmentStatus.Active
                    },
                    new Enrollment
                    {
                        StudentId = students[3].Id,
                        CourseId = 3,
                        EnrollmentDate = DateTime.Now,
                        Progress = 100,
                        Status = EnrollmentStatus.Completed,
                        FinalGrade = 88
                    },
                    new Enrollment
                    {
                        StudentId = students[4].Id,
                        CourseId = 1,
                        EnrollmentDate = DateTime.Now,
                        Progress = 0,
                        Status = EnrollmentStatus.Dropped
                    }
                };

                context.Enrollments.AddRange(enrollments);
                context.SaveChanges();
            }
        }
    }
}
