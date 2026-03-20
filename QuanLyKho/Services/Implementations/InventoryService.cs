using AutoMapper;
using QuanLyKho.DTOs.Inventory;
using QuanLyKho.Repositories.Interfaces;
using QuanLyKho.Services.Interfaces;

namespace QuanLyKho.Services.Implementations
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InventoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InventoryDto>> GetAllAsync()
        {
            var inventories = await _unitOfWork.Inventories.GetAllAsync();
            return _mapper.Map<IEnumerable<InventoryDto>>(inventories);
        }

        public async Task<InventoryDto> GetByIdAsync(int id)
        {
            var inventory = await _unitOfWork.Inventories.GetByIdAsync(id);
            if (inventory == null) throw new KeyNotFoundException($"Không tìm thấy tồn kho với id {id}");
            return _mapper.Map<InventoryDto>(inventory);
        }
    }
}