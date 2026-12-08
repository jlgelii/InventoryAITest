using CleanArchitecture.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Infrastructure.Database
{
    internal static class SeedDataBuilderExtension
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            SeedUserAccount(modelBuilder);
        }


        private static void SeedUserAccount(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserAccount>().HasData(new
            {
                Id = 1, Username = "Admin", Password = "Admin", Deleted = false
            });
        }
    }
}
