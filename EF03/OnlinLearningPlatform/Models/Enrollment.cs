using EF03.OnlinLearningPlatform.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF03.OnlinLearningPlatform.Models
{
    public class Enrollment
    {
        public int StudentId { get; set; }

        public int CourseId { get; set; }

        public DateTime EnrollmentDate { get; set; }

        public decimal Progress { get; set; }

        public EnrollmentStatus Status { get; set; }

        public decimal? FinalGrade { get; set; }

        public Student Student { get; set; }

        public Course Course { get; set; }
    }
}
