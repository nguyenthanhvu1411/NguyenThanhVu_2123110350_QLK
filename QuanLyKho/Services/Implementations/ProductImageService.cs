using AutoMapper;
using QuanLyKho.DTOs.ProductImage;
using QuanLyKho.Entities;
using QuanLyKho.Repositories.Interfaces;
using QuanLyKho.Services.Interfaces;

namespace QuanLyKho.Services.Implementations
{
    public class ProductImageService : IProductImageService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductImageService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductImageDto>> GetByProductIdAsync(int productId)
        {
            var images = await _unitOfWork.ProductImages.GetByProductIdAsync(productId);
            return _mapper.Map<IEnumerable<ProductImageDto>>(images);
        }

        public async Task<ProductImageDto> AddAsync(CreateProductImageDto dto, string createdBy)
        {
            // Validate product exists
            var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
            if (product == null)
                throw new KeyNotFoundException($"Không tìm thấy sản phẩm với id {dto.ProductId}");

            // Count existing images
            var existingImages = await _unitOfWork.ProductImages.GetByProductIdAsync(dto.ProductId);
            if (existingImages.Count() >= 5)
                throw new InvalidOperationException("Mỗi sản phẩm chỉ được tối đa 5 ảnh.");

            // If this is the first image, set as main automatically
            if (!existingImages.Any())
                dto.IsMain = true;

            var image = _mapper.Map<ProductImage>(dto);
            image.CreatedBy = createdBy;

            // If setting as main, ensure only one main
            if (image.IsMain)
                await _unitOfWork.ProductImages.SetMainImageAsync(dto.ProductId, 0); // reset all

            var created = await _unitOfWork.ProductImages.AddAsync(image);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<ProductImageDto>(created);
        }

        public async Task UpdateAsync(int id, UpdateProductImageDto dto, string updatedBy)
        {
            var image = await _unitOfWork.ProductImages.GetByIdAsync(id);
            if (image == null)
                throw new KeyNotFoundException($"Không tìm thấy ảnh với id {id}");

            _mapper.Map(dto, image);
            image.UpdatedBy = updatedBy;

            // If setting as main, reset all others for same product
            if (dto.IsMain == true)
                await _unitOfWork.ProductImages.SetMainImageAsync(image.ProductId, id);

            _unitOfWork.ProductImages.Update(image);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var image = await _unitOfWork.ProductImages.GetByIdAsync(id);
            if (image == null)
                throw new KeyNotFoundException($"Không tìm thấy ảnh với id {id}");

            _unitOfWork.ProductImages.Delete(image);
            await _unitOfWork.CompleteAsync();
        }

        public async Task SetMainImageAsync(int productId, int imageId)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null)
                throw new KeyNotFoundException($"Không tìm thấy sản phẩm với id {productId}");

            var image = await _unitOfWork.ProductImages.GetByIdAsync(imageId);
            if (image == null || image.ProductId != productId)
                throw new KeyNotFoundException($"Không tìm thấy ảnh với id {imageId} thuộc sản phẩm này");

            await _unitOfWork.ProductImages.SetMainImageAsync(productId, imageId);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteByProductIdAsync(int productId)
        {
            await _unitOfWork.ProductImages.DeleteByProductIdAsync(productId);
            await _unitOfWork.CompleteAsync();
        }
    }
}