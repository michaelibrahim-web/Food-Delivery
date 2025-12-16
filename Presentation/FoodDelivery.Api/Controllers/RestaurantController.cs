using FoodDelivery.Contract.Request;
using FoodeDelivery.Application.Restuarants.Command;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FoodDelivery.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RestaurantController(IMediator mediator)
        {
            _mediator = mediator;
        }
        // Add restaurant related endpoints here
        [HttpPost("Create-Restaurant")]
        public async Task<IActionResult> CreateRestaurant(CreateRestaurantRequest request)
        {
    
            var command = new CreateRestuarantCommand(request.Name, request.Location);
            var res = await _mediator.Send(command);
            return Ok(res);

        }
        // Update restaurant
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRestaurant(int id, CreateRestaurantRequest request)
        {
            var command = new UpdateRestuarantCommand(id, request.Name, request.Location);
           var res= await _mediator.Send(command);
            return Ok(res);
        }
        // Get all restaurants
        [HttpGet("Get-Restaurants")]
        public async Task<IActionResult> GetRestaurants()
        {
            var command = new GetAllRetuarantQuery();
            var res = await _mediator.Send(command);
            return Ok(res);
        }
        //delete restaurant
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRestaurant(int id)
        {
            var command = new DeleteRestaurantCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
