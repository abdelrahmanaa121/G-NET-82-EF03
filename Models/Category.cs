using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_82_EF03.Models
{
    
    internal class Category
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        //selfref
        public int? ParentCategoryID { get; set; }
        public Category? ParentCategory{ get; set; }
        public ICollection<Category> SubCategory { get; set; } = new List<Category>();

        //NaviProp
        public ICollection<Course> courses { get; set; } = new List<Course>();
    }
}
