using Dapper;
using KioskServer.Infrastructure.Database;
using KioskServer.Models.Entities;
using System.Data;

namespace KioskServer.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly DbConnectionFactory _dbFactory;

    public OrderRepository(DbConnectionFactory dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<int> CreateAsync(Order order, List<OrderItem> items)
    {
        using var connection = _dbFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            var orderSql = @"
                INSERT INTO `order` (table_id, order_number, total_amount, status, ordered_at)
                VALUES (@TableId, @OrderNumber, @TotalAmount, @Status, @OrderedAt);
                SELECT LAST_INSERT_ID();";

            var orderId = await connection.ExecuteScalarAsync<int>(orderSql, order, transaction);

            var itemSql = @"
                INSERT INTO order_item (order_id, menu_id, menu_name, menu_price, quantity, subtotal)
                VALUES (@OrderId, @MenuId, @MenuName, @MenuPrice, @Quantity, @Subtotal);";

            foreach (var item in items)
            {
                item.OrderId = orderId;
                await connection.ExecuteAsync(itemSql, item, transaction);
            }

            transaction.Commit();
            return orderId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<Order?> GetByIdAsync(int orderId)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "SELECT * FROM `order` WHERE order_id = @OrderId";
        return await connection.QueryFirstOrDefaultAsync<Order>(sql, new { OrderId = orderId });
    }

    public async Task<List<OrderItem>> GetOrderItemsAsync(int orderId)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "SELECT * FROM order_item WHERE order_id = @OrderId";
        var items = await connection.QueryAsync<OrderItem>(sql, new { OrderId = orderId });
        return items.ToList();
    }

    public async Task<(List<Order> orders, int totalCount)> GetAllAsync(
        string? status, int? tableId, DateTime? fromDate, DateTime? toDate, int page, int pageSize)
    {
        using var connection = _dbFactory.CreateConnection();

        var whereClauses = new List<string>();
        var parameters = new DynamicParameters();

        if (!string.IsNullOrEmpty(status))
        {
            whereClauses.Add("status = @Status");
            parameters.Add("Status", status);
        }

        if (tableId.HasValue)
        {
            whereClauses.Add("table_id = @TableId");
            parameters.Add("TableId", tableId.Value);
        }

        if (fromDate.HasValue)
        {
            whereClauses.Add("created_at >= @FromDate");
            parameters.Add("FromDate", fromDate.Value);
        }

        if (toDate.HasValue)
        {
            whereClauses.Add("created_at <= @ToDate");
            parameters.Add("ToDate", toDate.Value);
        }

        var whereClause = whereClauses.Any() ? "WHERE " + string.Join(" AND ", whereClauses) : "";

        var countSql = $"SELECT COUNT(*) FROM `order` {whereClause}";
        var totalCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);

        var offset = (page - 1) * pageSize;
        parameters.Add("Offset", offset);
        parameters.Add("PageSize", pageSize);

        var dataSql = $@"
            SELECT * FROM `order` 
            {whereClause}
            ORDER BY created_at DESC
            LIMIT @Offset, @PageSize";

        var orders = await connection.QueryAsync<Order>(dataSql, parameters);

        return (orders.ToList(), totalCount);
    }

    public async Task UpdateStatusAsync(int orderId, string newStatus, int? userId)
    {
        using var connection = _dbFactory.CreateConnection();

        var sql = @"
            UPDATE `order`
            SET status = @Status,
                processed_by = @ProcessedBy,
                accepted_at = CASE WHEN @Status = 'ACCEPTED' AND accepted_at IS NULL THEN NOW() ELSE accepted_at END,
                completed_at = CASE WHEN @Status = 'COMPLETED' AND completed_at IS NULL THEN NOW() ELSE completed_at END
            WHERE order_id = @OrderId";

        await connection.ExecuteAsync(sql, new
        {
            OrderId = orderId,
            Status = newStatus,
            ProcessedBy = userId
        });
    }
}