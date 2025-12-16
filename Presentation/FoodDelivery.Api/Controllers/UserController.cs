using FoodDelivery.Contract.Request;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace FoodDelivery.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }
        //Create User
        [HttpPost("register")]


        public async Task<IActionResult> Register([FromBody] CreateUserResquest request)

        {

            var command = new RegisterUserCommand
            (
                request.Username,
                request.Email,
               request.PasswordHash
            );
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        //get Users
        [HttpGet("Get-Users")]
        public async Task<IActionResult> GetUsers()
        {
            var query = new GetUsersQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        //login User
        [HttpPost("Login-Users")]
        
        public async Task<IActionResult> LoginUser([FromBody] LoginRequest request)
        {
           
            var command = new LoginUserQueryCommand
            (
                
                 request.Username,
                  request.Password

            );
            var res = await _mediator.Send(command);
            return Ok(res);
        }
        //get User by Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var query = new GetUserByIdQuery(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        //update User
        [HttpPut("Update-user/{id}")]
        
        public async Task<IActionResult> UpdateUserRecord(int id,[FromBody] UpdateUserRequest request)
        {
            
            var command = new UpdateUserRecorderCommand
            (
                 id,
                 request.Username,
                request.Email,
                 request.FirstName,
                request.LastName,
                request.Role,
                request.Location
            );
            var res = await _mediator.Send(command);
            return Ok(res);
        }
        // DELETE: api/users/{id}
        [HttpDelete("delete-user/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var command = new DeleteUserCommand(id);

            var result = await _mediator.Send(command);

            if (!result)
                return NotFound($"User with id {id} not found.");

            return NoContent();
        }

    }
}
