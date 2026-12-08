using CleanArchitecture.Application.Configurations.Database;
using CleanArchitecture.Application.Configurations.Services;
using CleanArchitecture.Domain.Common;
using CleanArchitecture.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UserAccounts.Command.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Response<UserAccount>>
    {
        private readonly IUserAccountRepository _repository;

        public CreateUserCommandHandler(IUserAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<Response<UserAccount>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.FindActiveByUsername(request.Username, null, cancellationToken);

            if (user != null)
                return Response.Fail(user, "Username already exist.");

            user = UserAccount.Create(request.Username, request.Password);

            _repository.Add(user);
            _repository.SaveChanges();

            return Response.Success(user);
        }
    }
}
