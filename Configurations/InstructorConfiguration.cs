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
    internal class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> b)
        {
            b.HasKey(c => c.ID);
            b.Property(c => c.FullName);
            b.Property(c => c.FullName).IsRequired().HasMaxLength(150);
            b.Property(c => c.Email).IsRequired().HasMaxLength(150);
            b.Property(c => c.Bio).HasMaxLength(500);
            b.Property(c => c.JoinedAt).IsRequired();

            b.HasIndex(c => c.Email).IsUnique();

            //OnetoMany
            b.HasMany(c => c.courses)
                .WithOne(c => c.Instructor)
                .HasForeignKey(c => c.InstructorID)
                .OnDelete(DeleteBehavior.Restrict);
            //seed
            b.HasData(
           new Instructor { ID = 1, FullName = "Ahmed Hassan", Email = "ahmed.hassan@learn.com", Bio = "Senior .NET backend developer.", JoinedAt = new DateTime(2023, 1, 10) },
           new Instructor { ID = 2, FullName = "Sara Mostafa", Email = "sara.mostafa@learn.com", Bio = "Software architect and trainer.", JoinedAt = new DateTime(2023, 6, 1) },
           new Instructor { ID = 3, FullName = "Omar Khaled", Email = "omar.khaled@learn.com", Bio = null, JoinedAt = new DateTime(2024, 2, 20) }
       );


        }
    }
}
