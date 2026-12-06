using System;
using System.Collections.Generic;
using System.Text;

namespace EF03.OnlinLearningPlatform.Models
{
    public class Student
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public DateTime DateOfBirth { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
