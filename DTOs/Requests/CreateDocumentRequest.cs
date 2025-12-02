namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateDocumentRequest
    {
        public string DocumentType { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string? EntityType { get; set; }
        public int? EntityId { get; set; }
    }
}
