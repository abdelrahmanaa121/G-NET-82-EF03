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
    internal class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> b)
        {
            b.HasKey(e => new { e.StudentID, e.CourseID });
            b.Property(c => c.EnrolledAt).IsRequired();
            b.Property(c => c.ProgressPercentage).IsRequired().HasDefaultValue(0);
            b.Property(c => c.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
            b.Property(c => c.FinalGarde).HasPrecision(5, 2);
            //
            // Course -> Enrollments (cascade: deleting a course deletes its enrollments)
            b.HasOne(e => e.Course)
                   .WithMany(c => c.Enrollments)
                   .HasForeignKey(e => e.CourseID)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
