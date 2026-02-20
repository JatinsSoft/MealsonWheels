using Microsoft.AspNetCore.Http;

namespace WC.Shared.DTO.Files
{
    public class UploadFilesRequestDto
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int? SubsectionId { get; set; }
        public IEnumerable<IFormFile> Files { get; set; } = [];
        public string? Remark { get; set; }
    }
}
