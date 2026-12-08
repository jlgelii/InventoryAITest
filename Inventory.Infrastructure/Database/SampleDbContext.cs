using Inventory.Application.Configurations.Database;
using Inventory.Application.Configurations.Services;
using Inventory.Domain.Common;
using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Database
{
    public class SampleDbContext : DbContext, ISampleDbContext
    {
        private readonly string _databaseName;
        private readonly IJwtServices _jwtServices;
        private readonly IDateTimeService _dateTimeService;

        #region Constructor
        public SampleDbContext(IConnectionsConfigurations connections,
            IDateTimeService dateTimeService,
            IJwtServices jwtServices)
        {
            _databaseName = connections.GetConnectionString();
            _dateTimeService = dateTimeService;
            _jwtServices = jwtServices;
        }

        public SampleDbContext(DbContextOptions options,
            IDateTimeService dateTimeService,
            IJwtServices jwtServices) : base(options)
        {
            this._dateTimeService = dateTimeService;
            _jwtServices = jwtServices;
        }
        #endregion


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserAccount>()
                .HasQueryFilter(u => !u.Deleted);

            base.OnModelCreating(modelBuilder);
            modelBuilder.Seed();
        }


        public DbSet<UserAccount> UserAccount { get; set; }


        #region Private override
        void ISampleDbContext.SaveChanges()
        {
            SaveChanges();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!string.IsNullOrEmpty(_databaseName))
                optionsBuilder.UseSqlServer(_databaseName);
        }

        public override int SaveChanges()
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntities>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedBy = _jwtServices.GetLoggedUser().UserId;
                        entry.Entity.CreatedDate = _dateTimeService.Now;
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedBy = _jwtServices.GetLoggedUser().UserId;
                        entry.Entity.UpdatedDate = _dateTimeService.Now;
                        break;
                }
            }

            return base.SaveChanges();
        }
        #endregion
    }
}
