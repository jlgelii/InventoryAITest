using CleanArchitecture.Application.Configurations.Database;
using CleanArchitecture.Application.Configurations.Services;
using CleanArchitecture.Domain.Common;
using CleanArchitecture.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UserAccounts.Command.UpdateUser
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Response<UserAccount>>
    {
        private readonly IUserAccountRepository _repository;

        public UpdateUserCommandHandler(IUserAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<Response<UserAccount>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.FindActiveById(request.Id, cancellationToken);

            if (user == null)
                return Response.Fail(user, "User does not exist");

            var isExist = await _repository.FindActiveByUsername(request.Username, request.Id, cancellationToken);

            if (isExist != null)
                return Response.Fail(isExist, "Username already used.");

            user.Update(request.Username, request.Password);

            _repository.SaveChanges();

            return Response.Success(user);
        }
    }
}
