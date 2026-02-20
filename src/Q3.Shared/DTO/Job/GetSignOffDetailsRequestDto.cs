namespace WC.Shared.DTO.Job
{
    public class GetSignOffDetailsRequestDto
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public string Type { get; set; }
    }
}
