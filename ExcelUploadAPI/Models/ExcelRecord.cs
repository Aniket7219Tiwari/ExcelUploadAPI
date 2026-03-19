namespace ExcelUploadAPI.Models
{
    public class ExcelRecord
    {
        public int Id { get; set; }

        public string Data { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
