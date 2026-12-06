using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_82_EF03.Models
{
    enum Courselevel
    {
      Beginner=1,
        Intermediate=2,
        Advanced=3
    }
    internal class Course
    {
        public int ID { get; set; }
        public string Title { get; set; } = null!;
        public string? Decription { get; set; }
        public decimal Price { get; set; }
        public Courselevel Level{ get; set; }
        public DateTime? PublishedAt { get; set; }
        public bool IsPublished { get; set; }

        //NaviPROP
        public int InstructorID { get; set; }
        public Instructor? Instructor { get; set; }
        public int CategoryID { get; set; }
        public Category? Category { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }=new List<Enrollment>();
    }
}
