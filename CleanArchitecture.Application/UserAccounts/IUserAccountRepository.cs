using CleanArchitecture.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UserAccounts
{
    public interface IUserAccountRepository
    {
        Task<UserAccount> FindActiveById(int id, CancellationToken cancellationToken);
        Task<UserAccount> FindActiveByUsername(string username, int? excludedId, CancellationToken cancellationToken);
        void Add(UserAccount user);
        void SaveChanges();
    }
}
