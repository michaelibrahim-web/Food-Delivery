using FoodDelivery.Contract.Request;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodController : ControllerBase
    {
        private readonly IMediator _mediator;
        public FoodController(IMediator mediator)
        {
            _mediator = mediator;

        }
        //get all food 
        [HttpGet("get-foods")]
        public async Task<IActionResult> GetFoods()
        {
            var query = new GetAllFoodCommand();
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        //get food by id
        [HttpGet("get-food-by-id/{id}")]
      
        public async Task<IActionResult> GetFood(int id) {
            var query = new GetFoodByIdQuery(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        //register food
        [HttpPost("register-food")]
        public async Task<IActionResult> RegisterFood([FromBody] CreateFoodRequest request)
        {
            var command = new AddFoodCommand(
                request.Name,
                request.Price
                );
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        //update food
        [HttpPut("update-food/{foodId}")]
        public async Task<IActionResult> UpdateFood(int foodId, [FromBody] CreateFoodRequest request)
        {
            var command = new UpdateFoodCommand(
                foodId,
                request.Name,
                request.Price
                );
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        //Delete food
        [HttpDelete("delete-food/{foodId}")]
        public async Task<IActionResult> DeleteFood(int foodId)
        {
            var command = new DeleteFoodCommand(foodId);
            var result = await _mediator.Send(command);
            if (!result)
            {
                return NotFound();
            }
            return Ok();
        }

    }
}
