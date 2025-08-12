namespace WebApiCredentials.Domain.Entities
{
    public partial class Country : BaseEntity
    {
        public Country()
        {
            Provinces = new HashSet<Province>();
        }

        public virtual ICollection<Province> Provinces { get; set; }
    }
}
