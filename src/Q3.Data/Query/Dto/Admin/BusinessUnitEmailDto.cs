
namespace WC.Data.Query.Dto.Admin
{ 
    public class BusinessUnitEmailDto
    {
        public int BusinessUnitId { get; set; }
        public string BusinessUnitName { get; set; } = string.Empty;
        public List<string> Emails { get; set; } = new();
    }
}
