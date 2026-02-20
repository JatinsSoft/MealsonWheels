namespace WC.Data.Query.Entities.Abstractions
{
    public abstract class BaseEntity
    {
        public int CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }

    }
}
