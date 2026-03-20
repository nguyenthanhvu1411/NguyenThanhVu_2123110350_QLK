using QuanLyKho.DTOs.Order;

namespace QuanLyKho.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetAllAsync();
    }
}