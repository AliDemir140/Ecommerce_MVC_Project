using DataAccess.Entities.Concretes;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DataAccess.Seeds;
using DataAccess.Configurations.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Configurations.Concretes
{
    internal class CategoryConfiguration: BaseConfiguration<Category> 
    {

        public override void Configure(EntityTypeBuilder<Category> builder)
        {
            builder
                .Property(x => x.CategoryName)
                .HasMaxLength(255)
                .IsRequired(true);

            builder
              .Property(x => x.Description)
              .IsRequired(false)
              .HasMaxLength(500);

            builder.HasData(CategorySeeder.GetFakeCategories());

            base.Configure(builder);
        }
    }
}
