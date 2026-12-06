using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_82_EF03.Models
{
    internal class Instructor
    {
        public int ID { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Bio { get; set; }
        public DateTime JoinedAt { get; set; }
        //navigation prop
        public ICollection<Course> courses { get; set; } = new List<Course>();

    }
}
