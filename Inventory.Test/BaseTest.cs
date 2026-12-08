using Inventory.Application.Configurations.Services;
using Inventory.Infrastructure.Database;
using Inventory.Application.UserAccounts;
using Inventory.Test.Configurations.Database;
using Inventory.Test.Configurations.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Test
{

    public class BaseTest : IDisposable
    {
        public readonly SampleDbContext _context;
        public readonly IJwtServices _jwtServices;
        public readonly IDateTimeService _dateTimeService;
        public readonly IUserAccountRepository _userAccountRepository;


        public BaseTest()
        {
            _jwtServices = new JwtServiceTest();
            _dateTimeService = new DateTimeServiceTest();

            var option = new DbContextOptionsBuilder<SampleDbContext>()
                                                   .UseInMemoryDatabase(databaseName: "SampleDb")
                                                   .UseInternalServiceProvider(new ServiceCollection().AddEntityFrameworkInMemoryDatabase()
                                                                                                      .BuildServiceProvider())
                                                   .Options;

            _context = new SampleDbContext(option, _dateTimeService, _jwtServices);
            _userAccountRepository = new UserAccountRepository(_context);
            SeedTestData.Seed(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
