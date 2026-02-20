namespace WC.Shared.DTO.Files
{
    public class DownloadAllFilesRequestDto
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int? SubsectionId { get; set; }
    }
}
