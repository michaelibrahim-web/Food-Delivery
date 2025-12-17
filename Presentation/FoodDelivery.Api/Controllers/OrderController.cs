using FoodDelivery.Contract.Request;
using FoodDelivery.Domain.Interface.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FoodDelivery.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace FoodDelivery.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;
     [Authorize]
        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder(CreateOrderRequest request)
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);
            var order = new CreateOrderCommand(
            int.Parse(userId.Value),
            request.FoodId,
            request.RestuarantId);
            await _mediator.Send(order);
             return Ok();
        }
        //GET ALL ORDERS
        [HttpGet("get-orders")]
        public async Task<IActionResult> GetOrders()
        {
            var query = new GetAllOrdersQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        //get all order by user id
        [HttpGet("get-orders-by-userid")]
        public async Task<IActionResult> GetOrdersByUserId()
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);
            var query = new GetOrderByUserIdQuery(int.Parse(userId.Value));
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        //delete order by id
        [HttpDelete("delete-order/{orderId}")]
        public async Task<IActionResult> DeleteOrder(int orderId)
        {
            var command = new DeleteOrderCommand(orderId);
            var result = await _mediator.Send(command);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
