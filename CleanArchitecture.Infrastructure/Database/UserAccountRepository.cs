using CleanArchitecture.Application.UserAccounts;
using CleanArchitecture.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CleanArchitecture.Infrastructure.Database
{
    public class UserAccountRepository : IUserAccountRepository
    {
        private readonly SampleDbContext _context;

        public UserAccountRepository(SampleDbContext context)
        {
            _context = context;
        }

        public Task<UserAccount> FindActiveById(int id, CancellationToken cancellationToken)
        {
            return _context.UserAccount.FirstOrDefaultAsync(u => u.Id == id && !u.Deleted, cancellationToken);
        }

        public Task<UserAccount> FindActiveByUsername(string username, int? excludedId, CancellationToken cancellationToken)
        {
            return _context.UserAccount.FirstOrDefaultAsync(
                u => u.Username == username && (!excludedId.HasValue || u.Id != excludedId.Value) && !u.Deleted,
                cancellationToken);
        }

        public void Add(UserAccount user) => _context.UserAccount.Add(user);

        // The context's synchronous SaveChanges applies the existing audit fields.
        public void SaveChanges() => _context.SaveChanges();
    }
}
