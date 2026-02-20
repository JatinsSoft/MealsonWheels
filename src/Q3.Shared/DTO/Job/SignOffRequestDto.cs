namespace WC.Shared.DTO.Job

{
    public class SignOffRequestDto
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public string Type { get; set; } = string.Empty;
    }

}
