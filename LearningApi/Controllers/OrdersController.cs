using Learning.Api.Exceptions;
using Learning.Application;
using Learning.Application.DTO;
using Microsoft.AspNetCore.Mvc;

namespace LearningApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class OrdersController : ControllerBase
    {
        private readonly IServiceOrder _serviceOrder;
        
        public OrdersController(IServiceOrder serviceOrder)
        {
            _serviceOrder = serviceOrder;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderDTO dto, [FromHeader(Name = "Idempotency-Key")] Guid IdempotencyKey, [FromHeader(Name = "Client-ID")] Guid ClientID, CancellationToken cancellationToken)
        {
            if(IdempotencyKey == Guid.Empty)
            {
                throw new MissingParameterException("Idempotency-Key header is required.");
            }

            if(ClientID == Guid.Empty)
            {
                throw new MissingParameterException("Client-ID header is required.");
            }

            var result = await _serviceOrder.CreateOrder(IdempotencyKey, ClientID, dto, cancellationToken);
            
            if(result.WasCreated)
            {
                return CreatedAtAction(nameof(GetOrderById), new { id = result.OrderDTO.OrderId }, result);
            }
            else
            {
                return Ok(result.OrderDTO);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(Guid id, CancellationToken cancellationToken)
        {
            var order = await _serviceOrder.GetOrderById(id, cancellationToken);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }
    }
}
