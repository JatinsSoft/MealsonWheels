namespace WC.Data.Query.Dto.Job
{
 
    public class FinalDeclarationStatusCheckResponseDto
    {
        public bool CanSignFinalDeclaration { get; set; }
        public DateTime? DraftDeliverableDate { get; set; }
        public DateTime? FinalDeliverableDate { get; set; }

        public List<SectionValidationStatusDto> Sections { get; set; } = new();
    }

    public class SectionValidationStatusDto
    {
        public int SectionId { get; set; }
        public string SectionName { get; set; } = string.Empty;
        public bool HasComment { get; set; }
        public bool HasDocument { get; set; }
        public bool AllCommentsResolved { get; set; }
        public bool IsComplete { get; set; }
        public bool IsSectionCompleteForFinalDeclaration { get; set; }

        // Sign-off info for this section
        public bool EpSignOff { get; set; }
        public bool ElSignOff { get; set; }
        public bool EqrSignOff { get; set; }
        public SignOffDetailsDto SignOffDetails { get; set; } = new SignOffDetailsDto();
    }

    public class SignOffRawDto
    {
        public int SectionId { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime? SignedAt { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
    }

}

