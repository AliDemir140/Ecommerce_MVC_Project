using DataAccess.Configurations.Concretes;
using DataAccess.Entities.Concretes;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;



namespace DataAccess.Context
{
    public class ProjeContext:IdentityDbContext
    {
        public ProjeContext(DbContextOptions<ProjeContext> options): base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfiguration(new CategoryConfiguration());

            base.OnModelCreating(builder);
        }
    }
}
