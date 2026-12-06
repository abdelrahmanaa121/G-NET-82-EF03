using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_82_EF03.Models
{
    enum EnrollmentStatus
    {
        Active=1,
        Completed=2,
        Dropped=3
    }
    internal class Enrollment
    {
        public int StudentID { get; set; }
        public Student? Student { get; set; }
        public int CourseID { get; set; }
        public Course? Course { get; set; }
        public DateTime EnrolledAt { get; set; }
        public int ProgressPercentage { get; set; }
        public EnrollmentStatus Status { get; set; }
        public decimal? FinalGarde { get; set; }
    }
}
