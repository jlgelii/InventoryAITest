using Inventory.Domain.Entities;
using Inventory.Infrastructure.Database;
using Inventory.Test.Configurations.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Xunit;

namespace Inventory.Test.Configurations.Database
{
    public class MigrationMetadataTests
    {
        [Fact]
        public void MigrationAndSnapshot_AreDiscoverableWithRenamedEntity()
        {
            var options = new DbContextOptionsBuilder<SampleDbContext>()
                .UseSqlServer("Server=localhost;Database=InventoryMetadataTest;Trusted_Connection=True;")
                .Options;
            using var context = new SampleDbContext(options, new DateTimeServiceTest(), new JwtServiceTest());
            var migrations = context.GetService<IMigrationsAssembly>();
            const string migrationId = "20230721182615_intial-migration";

            var migrationType = Assert.Single(migrations.Migrations);
            Assert.Equal(migrationId, migrationType.Key);
            var migration = migrations.CreateMigration(migrationType.Value, context.Database.ProviderName);
            Assert.NotNull(migration.TargetModel.FindEntityType(typeof(UserAccount).FullName));
            Assert.NotNull(migrations.ModelSnapshot.Model.FindEntityType(typeof(UserAccount).FullName));
            Assert.Collection(migration.UpOperations,
                operation => Assert.Equal("UserAccount", Assert.IsType<CreateTableOperation>(operation).Name),
                operation => Assert.Equal("UserAccount", Assert.IsType<InsertDataOperation>(operation).Table));
            Assert.Equal("UserAccount", Assert.IsType<DropTableOperation>(Assert.Single(migration.DownOperations)).Name);
        }
    }
}
