namespace WebApiCredentials.Application.Dtos.Province.Request
{
    public class ProvinceRequestDto
    {
        public int CountryId { get; set; }
        public string Name { get; set; } = null!;
        public int State { get; set; }
    }
}
