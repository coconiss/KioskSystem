using KioskServer.Hubs;
using KioskServer.Models.DTOs.Order;
using KioskServer.Models.Responses;
using KioskServer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace KioskServer.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IHubContext<OrderHub> _hubContext;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IOrderService orderService,
        IHubContext<OrderHub> hubContext,
        ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _hubContext = hubContext;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        try
        {
            var order = await _orderService.CreateOrderAsync(request);

            await _hubContext.Clients.All.SendAsync("OrderCreated",
                order.OrderId, order.OrderNumber, order.TableId);

            return CreatedAtAction(nameof(GetOrderById),
                new { id = order.OrderId },
                ApiResponse<OrderDto>.SuccessResult(order));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object>.Failure("INVALID_REQUEST", ex.Message));
        }
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetOrders(
        [FromQuery] string? status = null,
        [FromQuery] int? tableId = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await _orderService.GetOrdersAsync(status, tableId, fromDate, toDate, page, pageSize);
        return Ok(ApiResponse<object>.SuccessResult(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null)
            return NotFound(ApiResponse<object>.Failure("ORDER_NOT_FOUND", "주문을 찾을 수 없습니다."));

        return Ok(ApiResponse<OrderDto>.SuccessResult(order));
    }

    [HttpPatch("{id}/status")]
    [Authorize]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        try
        {
            var userId = int.Parse(User.FindFirst("userId")!.Value);
            await _orderService.UpdateOrderStatusAsync(id, request.Status, userId);

            await _hubContext.Clients.All.SendAsync("OrderStatusChanged", id, request.Status);

            return Ok(ApiResponse<object>.SuccessResult(new { orderId = id, status = request.Status }));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object>.Failure("INVALID_STATUS", ex.Message));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Failure("ORDER_NOT_FOUND", ex.Message));
        }
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> CancelOrder(int id)
    {
        try
        {
            await _orderService.CancelOrderAsync(id);

            await _hubContext.Clients.All.SendAsync("OrderStatusChanged", id, "CANCELLED");

            return Ok(ApiResponse<object>.SuccessResult(null, "주문이 취소되었습니다."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<object>.Failure("CANNOT_CANCEL", ex.Message));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Failure("ORDER_NOT_FOUND", ex.Message));
        }
    }
}