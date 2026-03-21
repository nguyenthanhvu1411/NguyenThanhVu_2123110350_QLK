using QuanLyKho.DTOs.Customer;

namespace QuanLyKho.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerListDto>> GetAllAsync(CustomerQueryDto query);
        Task<CustomerDto> GetByIdAsync(int id);
        Task<CustomerDto> CreateAsync(CreateCustomerDto dto, string createdBy);
        Task UpdateAsync(int id, UpdateCustomerDto dto, string updatedBy);
        Task DeleteAsync(int id, string deletedBy);
        Task<bool> ToggleActiveAsync(int id, string updatedBy);
    }
}