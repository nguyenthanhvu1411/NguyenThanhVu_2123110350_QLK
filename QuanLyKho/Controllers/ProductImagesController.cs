using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKho.DTOs.ProductImage;
using QuanLyKho.Services.Interfaces;
using System.Security.Claims;

namespace QuanLyKho.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductImagesController : ControllerBase
    {
        private readonly IProductImageService _productImageService;

        public ProductImagesController(IProductImageService productImageService)
        {
            _productImageService = productImageService;
        }

        [HttpGet("product/{productId}")]
        [Authorize(Policy = "StaffReadOnly")]
        public async Task<IActionResult> GetByProductId(int productId)
        {
            var images = await _productImageService.GetByProductIdAsync(productId);
            return Ok(images);
        }

        [HttpPost]
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<IActionResult> Create([FromBody] CreateProductImageDto dto)
        {
            var createdBy = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            var image = await _productImageService.AddAsync(dto, createdBy);
            return CreatedAtAction(nameof(GetByProductId), new { productId = dto.ProductId }, image);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductImageDto dto)
        {
            var updatedBy = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            await _productImageService.UpdateAsync(id, dto, updatedBy);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _productImageService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPut("set-main/{productId}/{imageId}")]
        [Authorize(Policy = "ManagerOrAdmin")]
        public async Task<IActionResult> SetMainImage(int productId, int imageId)
        {
            await _productImageService.SetMainImageAsync(productId, imageId);
            return NoContent();
        }
    }
}