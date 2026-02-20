namespace WC.Shared.DTO.Job
{
    public class SaveJobSectionDescriptionDto
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
