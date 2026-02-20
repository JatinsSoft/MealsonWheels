
namespace  WC.Shared.DTO.Job
{
    public class GetSignOffDetailsResponseDto
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public bool EpSignOff { get; set; }
        public bool ElSignOff { get; set; }
        public bool EqrSignOff { get; set; }
        // key added for FE to identify supplement section to enable signoff button 
        public bool IsCompleteForSupplementSection { get; set; } = false;
        public SignOffDetailsDto SignOffDetails { get; set; } = new();
    }

    public class SignOffDetailsDto
    {
        public SignerInfoDto Ep { get; set; }
        public SignerInfoDto El { get; set; }
        public SignerInfoDto Eqr { get; set; }
    }

    public class SignerInfoDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime? SignedAt { get; set; }
        public string Designation { get; set; }
    }
}

