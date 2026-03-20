using System.ComponentModel.DataAnnotations;

namespace QuanLyKho.DTOs.GoodsReceipt
{
    public class CreateGoodsReceiptDto
    {
        [Required]
        public int PurchaseOrderId { get; set; } // Id của Order (PO)
        public List<GoodsReceiptItemDto> Items { get; set; } = new List<GoodsReceiptItemDto>();
    }

    public class GoodsReceiptItemDto
    {
        public int ProductId { get; set; }
        public int ExpectedQuantity { get; set; }
        public int ReceivedQuantity { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public DateTime? ManufacturingDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? LocationId { get; set; } // gợi ý từ hệ thống
    }
}