namespace WC.Data.Query.Dto.Job
{
    public class ViewDocumentDetailsResponseDto
    {
        public List<DocumentDetailsDto> Documents { get; set; } = new();
        public string? SectionDescription { get; set; }

        public string? Description { get; set;}
    }

    public class DocumentDetailsDto
    {
        public int DocumentId { get; set; }
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int? SubsectionId { get; set; }
        public bool IsLastReopenDocument { get; set; }
        public string? FileName { get; set; }
        public string? Remark { get; set; }
        
        public string? UploadedBy { get; set; }
        public DateTime? UploadedAt { get; set; }
        public bool EpSignOff { get; set; }
        public bool ElSignOff { get; set; }
        public bool EqrSignOff { get; set; }
        public SignOffDetailsDto SignOffDetails { get; set; } = new();

    }
}


