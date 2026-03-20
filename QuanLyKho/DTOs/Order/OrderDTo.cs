namespace QuanLyKho.DTOs.Order
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string OrderType { get; set; }
        public string Status { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}