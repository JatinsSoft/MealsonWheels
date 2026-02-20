
namespace WC.Shared.DTO.Job
{

    public class FinalDeclarationRequestDto
    {
        public int JobId { get; set; }
        public DateTime? DraftDeliverableDate { get; set; } 
        public DateTime? FinalDeliverableDate { get; set; }  
    }
}

