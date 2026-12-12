using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.Configurations.Database
{
    public interface ISampleDbContext
    {
        DbSet<UserAccount> UserAccount { get; set; }


        void SaveChanges();
    }
}
