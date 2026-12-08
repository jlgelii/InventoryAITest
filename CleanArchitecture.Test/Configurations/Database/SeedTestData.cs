using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Test.Configurations.Database
{
    public class SeedTestData
    {
        public static void Seed(SampleDbContext context)
        {
            SeedUserAccount(context);
        }

        public static void UnSeedData(SampleDbContext context)
        {
            if (context.UserAccount.Count() != 0)
                context.UserAccount.RemoveRange(context.UserAccount.ToList());

            context.SaveChanges();
        }




        private static void SeedUserAccount(SampleDbContext context)
        {
            var users = new List<UserAccount>()
            {
                UserAccount.Create("User1", "Password1"),
                UserAccount.Create("User2", "Password1"),
                UserAccount.Create("User3", "Password1"),
                UserAccount.Create("User4", "Password1"),
                UserAccount.Create("User5", "Password1"),
            };

            for (var index = 0; index < users.Count; index++)
                users[index].Id = index + 1;

            if (context.UserAccount.Count() == 0)
                context.AddRange(users);

            context.SaveChanges();
        }
    }
}
