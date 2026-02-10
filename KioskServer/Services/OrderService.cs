using KioskServer.Models.DTOs.Order;
using KioskServer.Models.Entities;
using KioskServer.Repositories;

namespace KioskServer.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMenuRepository _menuRepository;
    private readonly ITableRepository _tableRepository;

    public OrderService(
        IOrderRepository orderRepository,
        IMenuRepository menuRepository,
        ITableRepository tableRepository)
    {
        _orderRepository = orderRepository;
        _menuRepository = menuRepository;
        _tableRepository = tableRepository;
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request)
    {
        var table = await _tableRepository.GetByIdAsync(request.TableId);
        if (table == null || !table.IsActive)
            throw new ArgumentException("유효하지 않은 테이블입니다.");

        var menuIds = request.Items.Select(i => i.MenuId).ToList();
        var menus = await _menuRepository.GetByIdsAsync(menuIds);

        if (menus.Count != menuIds.Distinct().Count())
            throw new ArgumentException("존재하지 않는 메뉴가 포함되어 있습니다.");

        var unavailableMenus = menus.Where(m => !m.IsAvailable || m.IsSoldOut).ToList();
        if (unavailableMenus.Any())
            throw new ArgumentException($"주문 불가능한 메뉴: {string.Join(", ", unavailableMenus.Select(m => m.Name))}");

        var orderNumber = GenerateOrderNumber();
        decimal totalAmount = 0;
        var orderItems = new List<OrderItem>();

        foreach (var item in request.Items)
        {
            var menu = menus.First(m => m.MenuId == item.MenuId);
            var subtotal = menu.Price * item.Quantity;
            totalAmount += subtotal;

            orderItems.Add(new OrderItem
            {
                MenuId = menu.MenuId,
                MenuName = menu.Name,
                MenuPrice = menu.Price,
                Quantity = item.Quantity,
                Subtotal = subtotal
            });
        }

        var order = new Order
        {
            TableId = request.TableId,
            OrderNumber = orderNumber,
            TotalAmount = totalAmount,
            Status = "PENDING",
            OrderedAt = DateTime.UtcNow
        };

        var orderId = await _orderRepository.CreateAsync(order, orderItems);
        order.OrderId = orderId;

        return MapToDto(order, table.TableNumber, orderItems);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null) return null;

        var table = await _tableRepository.GetByIdAsync(order.TableId);
        var orderItems = await _orderRepository.GetOrderItemsAsync(orderId);

        return MapToDto(order, table!.TableNumber, orderItems);
    }

    public async Task<object> GetOrdersAsync(
        string? status, int? tableId, DateTime? fromDate, DateTime? toDate, int page, int pageSize)
    {
        var (orders, totalCount) = await _orderRepository.GetAllAsync(
            status, tableId, fromDate, toDate, page, pageSize);

        var orderDtos = new List<OrderDto>();
        foreach (var order in orders)
        {
            var table = await _tableRepository.GetByIdAsync(order.TableId);
            var orderItems = await _orderRepository.GetOrderItemsAsync(order.OrderId);
            orderDtos.Add(MapToDto(order, table!.TableNumber, orderItems));
        }

        return new
        {
            items = orderDtos,
            totalCount,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task UpdateOrderStatusAsync(int orderId, string newStatus, int userId)
    {
        var validStatuses = new[] { "PENDING", "ACCEPTED", "COOKING", "READY", "COMPLETED", "CANCELLED" };
        if (!validStatuses.Contains(newStatus))
            throw new ArgumentException("유효하지 않은 주문 상태입니다.");

        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
            throw new KeyNotFoundException("주문을 찾을 수 없습니다.");

        ValidateStatusTransition(order.Status, newStatus);

        await _orderRepository.UpdateStatusAsync(orderId, newStatus, userId);
    }

    public async Task CancelOrderAsync(int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
            throw new KeyNotFoundException("주문을 찾을 수 없습니다.");

        if (order.Status != "PENDING")
            throw new InvalidOperationException("대기 중인 주문만 취소할 수 있습니다.");

        await _orderRepository.UpdateStatusAsync(orderId, "CANCELLED", null);
    }

    private string GenerateOrderNumber()
    {
        return $"ORD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
    }

    private void ValidateStatusTransition(string currentStatus, string newStatus)
    {
        var validTransitions = new Dictionary<string, string[]>
        {
            { "PENDING", new[] { "ACCEPTED", "CANCELLED" } },
            { "ACCEPTED", new[] { "COOKING", "CANCELLED" } },
            { "COOKING", new[] { "READY" } },
            { "READY", new[] { "COMPLETED" } }
        };

        if (!validTransitions.ContainsKey(currentStatus) ||
            !validTransitions[currentStatus].Contains(newStatus))
        {
            throw new ArgumentException($"{currentStatus}에서 {newStatus}로 변경 불가");
        }
    }

    private OrderDto MapToDto(Order order, string tableNumber, List<OrderItem> items)
    {
        return new OrderDto
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            TableId = order.TableId,
            TableNumber = tableNumber,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            OrderedAt = order.OrderedAt,
            AcceptedAt = order.AcceptedAt,
            CompletedAt = order.CompletedAt,
            Items = items.Select(i => new OrderItemDto
            {
                OrderItemId = i.OrderItemId,
                MenuId = i.MenuId,
                MenuName = i.MenuName,
                MenuPrice = i.MenuPrice,
                Quantity = i.Quantity,
                Subtotal = i.Subtotal
            }).ToList()
        };
    }
}