using QuanLyKho.Data;
using QuanLyKho.Repositories.Implementations;
using QuanLyKho.Repositories.Interfaces;

public class UnitOfWork : IUnitOfWork
{
    private readonly WarehouseDbContext _context;
    public IProductRepository Products { get; }
    public IInventoryRepository Inventories { get; }
    public IOrderRepository Orders { get; }

    public UnitOfWork(WarehouseDbContext context)
    {
        _context = context;
        Products = new ProductRepository(_context);
        Inventories = new InventoryRepository(_context);
        Orders = new OrderRepository(_context);
    }

    public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();
    public void Dispose() => _context.Dispose();
}