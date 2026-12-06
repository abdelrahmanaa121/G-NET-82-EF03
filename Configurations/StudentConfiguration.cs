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
    internal class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> b)
        {
            b.HasKey(c => c.ID);
            b.Property(c => c.Name).IsRequired().HasMaxLength(150);
            b.Property(c => c.Email).IsRequired().HasMaxLength(150);
            b.Property(c => c.DOB).IsRequired();

            b.HasIndex(c => c.Email).IsUnique();

            //onetomany
            b.HasMany(c => c.enrollments)
                .WithOne(c => c.Student)
                .HasForeignKey(c => c.StudentID).
                OnDelete(DeleteBehavior.Cascade);
        }
    }
}
