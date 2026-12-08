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

namespace CleanArchitecture.Application.UserAccounts.Command.DeleteUser
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Response<UserAccount>>
    {
        private readonly IUserAccountRepository _repository;
        private readonly IJwtServices _jwtServices;
        private readonly IDateTimeService _dateTimeService;

        public DeleteUserCommandHandler(IUserAccountRepository repository,
            IJwtServices jwtServices,
            IDateTimeService dateTimeService)
        {
            this._repository = repository;
            this._jwtServices = jwtServices;
            this._dateTimeService = dateTimeService;
        }

        public async Task<Response<UserAccount>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.FindActiveById(request.Id, cancellationToken);

            if (user == null)
                return Response.Fail(user, "User does not exist.");

            user.SoftDelete(_jwtServices.GetLoggedUser().UserId, _dateTimeService.Now);

            _repository.SaveChanges();

            return Response.Success(user);
        }
    }
}
