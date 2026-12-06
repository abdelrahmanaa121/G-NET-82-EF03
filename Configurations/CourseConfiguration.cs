using G_NET_82_EF03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_82_EF03.Configurations
{
    internal class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> b)
        {
            b.HasKey(c => c.ID);
            b.Property(c => c.Title).IsRequired().HasMaxLength(150);
            b.Property(c => c.Decription).HasMaxLength(1000);
            b.Property(c => c.Price).IsRequired().HasPrecision(10,2);
            b.Property(c => c.Level).IsRequired().HasConversion<string>().HasMaxLength(20);
            b.Property(c => c.IsPublished).IsRequired().HasDefaultValue(false);
            b.Property(c => c.PublishedAt);
            //SEED
            b.HasData(
                 new Course { ID = 1, Title = "C# Fundamentals", Decription = "Learn C# from zero.", Price = 500m, Level = Courselevel.Beginner, IsPublished = true, PublishedAt = new DateTime(2024, 1, 5), InstructorID = 1, CategoryID = 1 },
            new Course { ID = 2, Title = "ASP.NET Core Web API", Decription = "Build REST APIs.", Price = 900m, Level = Courselevel.Intermediate, IsPublished = true, PublishedAt = new DateTime(2024, 3, 12), InstructorID = 1, CategoryID = 3 },
            new Course { ID = 3, Title = "EF Core Deep Dive", Decription = "Mappings, migrations, performance.", Price = 1200m, Level = Courselevel.Advanced, IsPublished = true, PublishedAt = new DateTime(2024, 5, 20), InstructorID = 2, CategoryID = 3 },
            new Course { ID = 4, Title = "Microservices with .NET", Decription = null, Price = 1500m, Level = Courselevel.Advanced, IsPublished = false, PublishedAt = null, InstructorID = 2, CategoryID = 2 },
            new Course { ID = 5, Title = "UI/UX Basics", Decription = "Design thinking essentials.", Price = 400m, Level = Courselevel.Beginner, IsPublished = true, PublishedAt = new DateTime(2024, 6, 1), InstructorID = 3, CategoryID = 5 },
            new Course { ID = 6, Title = "Figma for Developers", Decription = null, Price = 650m, Level = Courselevel.Intermediate, IsPublished = false, PublishedAt = null, InstructorID = 3, CategoryID = 4 }
                );
        }
    }
}
