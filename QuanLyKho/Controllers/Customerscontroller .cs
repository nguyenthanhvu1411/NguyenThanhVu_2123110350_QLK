using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKho.DTOs.Common;
using QuanLyKho.DTOs.Customer;
using QuanLyKho.Services.Interfaces;
using System.Security.Claims;

namespace QuanLyKho.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        private string CurrentUserId =>
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown";

        [HttpGet]
        [Authorize(Policy = "StaffReadOnly")]
        public async Task<ActionResult<ApiResponse<IEnumerable<CustomerListDto>>>> GetAll(
            [FromQuery] CustomerQueryDto query)
        {
            var result = await _customerService.GetAllAsync(query);
            return Ok(new ApiResponse<IEnumerable<CustomerListDto>>
            {
                Success = true,
                Data = result
            });
        }

        [HttpGet("{id:int}")]
        [Authorize(Policy = "StaffReadOnly")]
        public async Task<ActionResult<ApiResponse<CustomerDto>>> GetById(int id)
        {
            try
            {
                var data = await _customerService.GetByIdAsync(id);
                return Ok(new ApiResponse<CustomerDto> { Success = true, Data = data });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<CustomerDto>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPost]
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<ActionResult<ApiResponse<CustomerDto>>> Create(
            [FromBody] CreateCustomerDto dto)
        {
            try
            {
                var created = await _customerService.CreateAsync(dto, CurrentUserId);
                return CreatedAtAction(nameof(GetById), new { id = created.Id },
                    new ApiResponse<CustomerDto>
                    {
                        Success = true,
                        Message = "Tạo khách hàng thành công",
                        Data = created
                    });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new ApiResponse<CustomerDto>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> Update(
            int id, [FromBody] UpdateCustomerDto dto)
        {
            try
            {
                await _customerService.UpdateAsync(id, dto, CurrentUserId);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Cập nhật khách hàng thành công"
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpPatch("{id:int}/toggle-active")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<ApiResponse<object>>> ToggleActive(int id)
        {
            try
            {
                var isActive = await _customerService.ToggleActiveAsync(id, CurrentUserId);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = isActive ? "Đã kích hoạt khách hàng" : "Đã vô hiệu hóa khách hàng"
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            try
            {
                await _customerService.DeleteAsync(id, CurrentUserId);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Đã xóa khách hàng thành công"
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return UnprocessableEntity(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }
    }
}