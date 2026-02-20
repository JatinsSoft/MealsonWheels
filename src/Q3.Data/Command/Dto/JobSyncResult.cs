
namespace WC.Data.Command.Dto
{
    public class JobSyncResult
    {
        public string JobCode { get; set; }
        public string BU { get; set; }
        public List<String> EP { get; set; }
        public List<String> EL { get; set; }
        public List<String> EQR { get; set; }
        public bool IsNew { get; set; }
    }
}
