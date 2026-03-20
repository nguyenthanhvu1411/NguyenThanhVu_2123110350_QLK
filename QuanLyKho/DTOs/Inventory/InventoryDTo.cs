namespace QuanLyKho.DTOs.Inventory
{
    public class InventoryDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int LocationId { get; set; }
        public string LocationCode { get; set; } = string.Empty;
        public int? BatchId { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public int QuantityOnHand { get; set; }
        public int QuantityAllocated { get; set; }
        public int QuantityAvailable => QuantityOnHand - QuantityAllocated;
        public string Status { get; set; }
    }
}