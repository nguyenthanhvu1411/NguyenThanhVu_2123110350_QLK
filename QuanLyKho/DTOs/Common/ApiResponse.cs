namespace QuanLyKho.DTOs.Common
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty; // Gán giá trị mặc định
        public T? Data { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}