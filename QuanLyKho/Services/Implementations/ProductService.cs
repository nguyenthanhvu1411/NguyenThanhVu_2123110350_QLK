using AutoMapper;
using QuanLyKho.DTOs.Product;
using QuanLyKho.Entities;
using QuanLyKho.Repositories.Interfaces;
using QuanLyKho.Services.Interfaces;

namespace QuanLyKho.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto> GetByIdAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException($"Không tìm thấy sản phẩm với id {id}");
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto dto, string createdBy)
        {
            if (!await _unitOfWork.Products.IsSkuUniqueAsync(dto.SkuCode))
                throw new InvalidOperationException($"SKU {dto.SkuCode} đã tồn tại.");

            var product = _mapper.Map<Product>(dto);
            product.CreatedBy = createdBy;

            var created = await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<ProductDto>(created);
        }

        public async Task UpdateAsync(int id, UpdateProductDto dto, string updatedBy)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException($"Không tìm thấy sản phẩm với id {id}");

            if (!await _unitOfWork.Products.IsSkuUniqueAsync(dto.SkuCode, id))
                throw new InvalidOperationException($"SKU {dto.SkuCode} đã tồn tại.");

            _mapper.Map(dto, product);
            product.UpdatedBy = updatedBy;

            _unitOfWork.Products.Update(product);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException($"Không tìm thấy sản phẩm với id {id}");

            _unitOfWork.Products.Delete(product);
            await _unitOfWork.CompleteAsync();
        }
    }
}