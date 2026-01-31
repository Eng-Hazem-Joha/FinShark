using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {

        public AppDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Stock> Stocks { get; set; }

        public DbSet<Comment> Comments { get; set; }

        public DbSet<Portfolio> Portfolios { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Portfolio>(entity =>
            {
                entity.HasKey(e => new { e.AppuserId, e.StockId });

                entity.HasOne(e => e.AppUser)
                      .WithMany(u => u.Portfolios)
                      .HasForeignKey(e => e.AppuserId);

                entity.HasOne(e => e.Stock)
                      .WithMany(s => s.Portfolios)
                      .HasForeignKey(e => e.StockId);
            });





            var roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id = "8a7f7c1d-2a93-4e3c-9b6e-3f6a6b6e1111",
                    Name = "User",
                    NormalizedName = "USER",
                    ConcurrencyStamp = "1"
                },
                new IdentityRole
                {
                    Id = "3f9e0c62-1c89-4b3a-9e9c-7a6c9a222222",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = "2"
                }
            };
            builder.Entity<IdentityRole>().HasData(roles);
        }

    }
}