using CleanArchitecture.Application.UserAccounts.Queries.GetUsers;
using CleanArchitecture.Domain.Entities;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace CleanArchitecture.Test.Application.UserAccounts.Queries
{
    public class GetUsersTests : BaseTest
    {
        private readonly GetUsersQueryHandler _sutHandler;

        public GetUsersTests()
        {
            _sutHandler = new GetUsersQueryHandler(_context);
        }

        [Fact]
        public async void GetUsers_ShouldGetAllUsers()
        {
            // Arrange
            var query = new GetUsersQuery();

            // Act
            var response = await _sutHandler.Handle(query, CancellationToken.None);

            // Assert
            var expected = new List<UserAccount>()
            {
                UserAccount.Create("User1", "Password1"),
                UserAccount.Create("User2", "Password1"),
                UserAccount.Create("User3", "Password1"),
                UserAccount.Create("User4", "Password1"),
                UserAccount.Create("User5", "Password1"),
            };

            for (var index = 0; index < expected.Count; index++)
            {
                expected[index].Id = index + 1;
                expected[index].CreatedBy = _jwtServices.GetLoggedUser().UserId;
                expected[index].CreatedDate = _dateTimeService.Now;
            }

            response.Data.Count()
                .Should().Be(5);

            response.Data
                .Should().BeEquivalentTo(expected);
        }
    }
}
