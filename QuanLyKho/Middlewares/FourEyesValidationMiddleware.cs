using Microsoft.EntityFrameworkCore;
using QuanLyKho.Data;
using System.Security.Claims;

namespace QuanLyKho.Middlewares
{
    public class FourEyesValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public FourEyesValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, WarehouseDbContext dbContext)
        {
            // Kiểm tra nếu endpoint là phê duyệt (approve)
            if (context.Request.Path.StartsWithSegments("/api/orders") &&
                context.Request.Method.Equals("PATCH", StringComparison.OrdinalIgnoreCase) &&
                context.Request.Path.Value.Contains("/approve"))
            {
                var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }

                // Giả sử lấy id từ route
                var orderId = int.Parse(context.Request.RouteValues["id"]?.ToString());
                var order = await dbContext.Orders.FindAsync(orderId);
                if (order != null && order.CreatedBy == userId)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("Người tạo phiếu không được tự phê duyệt.");
                    return;
                }
            }
            await _next(context);
        }
    }
}