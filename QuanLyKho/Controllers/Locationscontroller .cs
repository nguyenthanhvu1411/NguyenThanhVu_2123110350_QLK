using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKho.DTOs.Common;
using QuanLyKho.DTOs.Location;
using QuanLyKho.Services.Interfaces;
using System.Security.Claims;

namespace QuanLyKho.Controllers
{
    /// <summary>
    /// Quản lý vị trí lưu kho (Location / Bin).
    /// GET: StaffReadOnly | POST/PUT: ManagerOrAdmin | DELETE: AdminOnly
    /// Đặc biệt: POST /bulk-create tạo hàng loạt theo dải (ManagerOrAdmin)
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LocationsController : ControllerBase
    {
        private readonly ILocationService _locationService;

        public LocationsController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        private string CurrentUserId =>
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown";

        // ── GET ───────────────────────────────────────────────────────────────

        /// <summary>Danh sách vị trí (filter theo kho, zone, status, type)</summary>
        [HttpGet]
        [Authorize(Policy = "StaffReadOnly")]
        public async Task<ActionResult<ApiResponse<IEnumerable<LocationListDTo>>>> GetAll(
            [FromQuery] LocationQueryDTo query)
        {
            var result = await _locationService.GetAllAsync(query);
            return Ok(result);
        }

        /// <summary>Chi tiết vị trí kèm hàng hóa đang lưu</summary>
        [HttpGet("{id:int}")]
        [Authorize(Policy = "StaffReadOnly")]
        public async Task<ActionResult<ApiResponse<LocationDTo>>> GetById(int id)
        {
            try
            {
                var data = await _locationService.GetByIdAsync(id);
                return Ok(new ApiResponse<LocationDTo> { Success = true, Data = data });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<LocationDTo>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        /// <summary>Tất cả vị trí trong một kho (dùng cho dropdown)</summary>
        [HttpGet("by-warehouse/{warehouseId:int}")]
        [Authorize(Policy = "StaffReadOnly")]
        public async Task<ActionResult<ApiResponse<IEnumerable<LocationListDTo>>>> GetByWarehouse(
            int warehouseId)
        {
            var data = await _locationService.GetByWarehouseAsync(warehouseId);
            return Ok(new ApiResponse<IEnumerable<LocationListDTo>>
            {
                Success = true,
                Data = data
            });
        }

        /// <summary>Gợi ý vị trí trống cho put-away (FIFO zone → rack)</summary>
        [HttpGet("available/{warehouseId:int}")]
        [Authorize(Policy = "StaffReadOnly")]
        public async Task<ActionResult<ApiResponse<IEnumerable<LocationListDTo>>>> GetAvailable(
            int warehouseId, [FromQuery] int limit = 10)
        {
            var data = await _locationService.GetAvailableAsync(warehouseId, limit);
            return Ok(new ApiResponse<IEnumerable<LocationListDTo>>
            {
                Success = true,
                Data = data
            });
        }

        // ── POST ──────────────────────────────────────────────────────────────

        /// <summary>Tạo một vị trí mới</summary>
        [HttpPost]
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<ActionResult<ApiResponse<LocationDTo>>> Create(
            [FromBody] CreateLocationDTo dto)
        {
            try
            {
                var created = await _locationService.CreateAsync(dto, CurrentUserId);
                return CreatedAtAction(nameof(GetById), new { id = created.Id },
                    new ApiResponse<LocationDTo>
                    {
                        Success = true,
                        Message = "Tạo vị trí thành công",
                        Data = created
                    });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new ApiResponse<LocationDTo>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        /// <summary>
        /// Tạo hàng loạt vị trí theo dải số.
        /// Ví dụ: Zone=A, Rack 1-5, Shelf 1-3, Bin 1-10 → tạo 150 vị trí
        /// </summary>
        [HttpPost("bulk-create")]
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> BulkCreate(
            [FromBody] BulkCreateLocationDTo dto)
        {
            try
            {
                var count = await _locationService.BulkCreateAsync(dto, CurrentUserId);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = $"Đã tạo thành công {count} vị trí",
                    Data = new { createdCount = count }
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        // ── PUT ───────────────────────────────────────────────────────────────

        /// <summary>Cập nhật vị trí (barcode, type, capacity, status, active)</summary>
        [HttpPut("{id:int}")]
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> Update(
            int id, [FromBody] UpdateLocationDTo dto)
        {
            try
            {
                await _locationService.UpdateAsync(id, dto, CurrentUserId);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Cập nhật vị trí thành công"
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        // ── DELETE ────────────────────────────────────────────────────────────

        /// <summary>Xóa mềm vị trí (chỉ Admin, chỉ khi không còn hàng)</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            try
            {
                await _locationService.DeleteAsync(id, CurrentUserId);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Đã xóa vị trí thành công"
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