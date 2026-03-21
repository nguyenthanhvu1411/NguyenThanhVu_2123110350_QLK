using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKho.DTOs.Category;
using QuanLyKho.DTOs.Common;
using QuanLyKho.Services.Interfaces;
using System.Security.Claims;

namespace QuanLyKho.Controllers
{
    /// <summary>
    /// Quản lý danh mục sản phẩm (Category).
    /// GET: StaffReadOnly | POST/PUT: ManagerOrAdmin | DELETE: AdminOnly
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        private string CurrentUserId =>
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown";

        // ── GET ───────────────────────────────────────────────────────────────

        /// <summary>Danh sách phẳng tất cả danh mục (kèm số sản phẩm)</summary>
        [HttpGet]
        [Authorize(Policy = "StaffReadOnly")]
        public async Task<ActionResult<ApiResponse<IEnumerable<CategoryListDto>>>> GetAll()
        {
            var data = await _categoryService.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<CategoryListDto>>
            {
                Success = true,
                Data = data
            });
        }

        /// <summary>Cây danh mục (root → con → cháu, max 2 cấp)</summary>
        [HttpGet("tree")]
        [Authorize(Policy = "StaffReadOnly")]
        public async Task<ActionResult<ApiResponse<IEnumerable<CategoryDto>>>> GetTree()
        {
            var data = await _categoryService.GetTreeAsync();
            return Ok(new ApiResponse<IEnumerable<CategoryDto>>
            {
                Success = true,
                Data = data
            });
        }

        /// <summary>Chi tiết một danh mục</summary>
        [HttpGet("{id:int}")]
        [Authorize(Policy = "StaffReadOnly")]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> GetById(int id)
        {
            try
            {
                var data = await _categoryService.GetByIdAsync(id);
                return Ok(new ApiResponse<CategoryDto> { Success = true, Data = data });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<CategoryDto>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        // ── POST ──────────────────────────────────────────────────────────────

        /// <summary>Tạo danh mục mới</summary>
        [HttpPost]
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> Create(
            [FromBody] CreateCategoryDto dto)
        {
            try
            {
                var created = await _categoryService.CreateAsync(dto, CurrentUserId);
                return CreatedAtAction(nameof(GetById), new { id = created.Id },
                    new ApiResponse<CategoryDto>
                    {
                        Success = true,
                        Message = "Tạo danh mục thành công",
                        Data = created
                    });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new ApiResponse<CategoryDto>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        // ── PUT ───────────────────────────────────────────────────────────────

        /// <summary>Cập nhật danh mục</summary>
        [HttpPut("{id:int}")]
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<ActionResult<ApiResponse<object>>> Update(
            int id, [FromBody] UpdateCategoryDto dto)
        {
            try
            {
                await _categoryService.UpdateAsync(id, dto, CurrentUserId);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Cập nhật danh mục thành công"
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

        /// <summary>Xóa mềm danh mục (chỉ Admin)</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            try
            {
                await _categoryService.DeleteAsync(id, CurrentUserId);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Đã xóa danh mục thành công"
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