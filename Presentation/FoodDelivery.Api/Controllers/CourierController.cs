using FoodDelivery.Contract.Request;
using MediatR;


using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CourierController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CourierController(IMediator mediator)
        {
            _mediator = mediator;
        }
        //get all couriers


        [HttpGet("get-couriers")]
        public async Task<IActionResult> GetCouriers()
        {
            var query = new GetAllCouriersQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }
        //register courier  
        [HttpPost("register-courier")]
        public async Task<IActionResult> RegisterCourier([FromBody] CreateCourierRequest request)
        {
            var command = new CreateCourierCommand(
               request.RestaurantId,
                request.Location
                );
            var result = await _mediator.Send(command);
            return Ok(result);
        }

    }
}
