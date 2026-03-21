namespace QuanLyKho.DTOs.ProductImage
{
    public class ProductImageDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsMain { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateProductImageDto
    {
        public int ProductId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsMain { get; set; } = false;
        public int SortOrder { get; set; } = 0;
    }

    public class UpdateProductImageDto
    {
        public string? ImageUrl { get; set; }
        public bool? IsMain { get; set; }
        public int? SortOrder { get; set; }
    }
}