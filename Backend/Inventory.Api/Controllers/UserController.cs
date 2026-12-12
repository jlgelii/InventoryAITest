using Inventory.Application.UserAccounts.Command.CreateUser;
using Inventory.Application.UserAccounts.Command.DeleteUser;
using Inventory.Application.UserAccounts.Command.UpdateUser;
using Inventory.Application.UserAccounts.Queries.GetUsers;
using Inventory.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            this._mediator = mediator;
        }


        /// <summary>
        /// Get users
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("")]
        public async Task<ActionResult<List<UserAccount>>> Get()
        {
            var response = await _mediator.Send(new GetUsersQuery());
            if (response.Error)
                return BadRequest(response.ModelStateError);

            return Ok(response.Data);
        }

        /// <summary>
        /// Create user
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("")]
        public async Task<ActionResult<UserAccount>> CreateUserAccount(CreateUserCommand command)
        {
            var response = await _mediator.Send(command);
            if (response.Error)
                return BadRequest(response.ModelStateError);

            return Ok(response.Data);
        }

        /// <summary>
        /// Update user
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("{id:int}")]
        public async Task<ActionResult<UserAccount>> UpdateUserAccount(int id, UpdateUserCommand command)
        {
            command.Id = id;

            var response = await _mediator.Send(command);
            if (response.Error)
                return BadRequest(response.ModelStateError);

            return Ok(response.Data);

        }

        /// <summary>
        /// Delete user
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{id:int}")]
        public async Task<ActionResult> DeleteUserAccount(int id)
        {
            var response = await _mediator.Send(new DeleteUserCommand(id));
            if (response.Error)
                return BadRequest(response.ModelStateError);

            return Ok(response.Data);
        }
    }
}
