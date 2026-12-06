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
    internal class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> b)
        {
            b.HasKey(k =>k.ID);
            b.Property(c => c.Name).IsRequired().HasMaxLength(100);
            b.Property(c => c.Description).HasMaxLength(500);
            //selfref
            b.HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategory)
                .HasForeignKey(c => c.ParentCategoryID)
                .OnDelete(DeleteBehavior.Restrict);
            //one>>>Many
            b.HasMany(c => c.courses)
                .WithOne(c => c.Category)
                .HasForeignKey(c => c.CategoryID)
                .OnDelete(DeleteBehavior.Restrict);
            //Seeding
            b.HasData(
                new Category { ID = 1, Name = "Programming", Description = "All programming topics", ParentCategoryID = null },
                new Category { ID = 2, Name = "Backend", Description = "Server-side development", ParentCategoryID = 1 },
                new Category { ID = 3, Name = "ASP.NET", Description = "ASP.NET Core and EF Core", ParentCategoryID = 2 },
                new Category { ID = 4, Name = "Design", Description = null, ParentCategoryID = null },
                new Category { ID = 5, Name = "UI/UX", Description = "User interface and experience", ParentCategoryID = 4 }
                    );
        }
    }
}
