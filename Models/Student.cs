using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_82_EF03.Models
{
    internal class Student
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime DOB { get; set; }
        //NavProp
        public ICollection<Enrollment> enrollments { get; set; } = new List<Enrollment>();
    }
}
