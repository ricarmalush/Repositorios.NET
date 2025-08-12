namespace WebApiCredentials.Domain.Entities
{
    public partial class Province : BaseEntity
    {
        public Province()
        {
            Communities = new HashSet<Community>();
        }
        public int CountryId { get; set; }
        public virtual Country Country { get; set; } = null!;
        public virtual ICollection<Community> Communities { get; set; }

    }
}
