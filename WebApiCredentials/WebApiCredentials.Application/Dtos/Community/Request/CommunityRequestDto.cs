namespace WebApiCredentials.Application.Dtos.Community.Request
{
    public class CommunityRequestDto
    {
        public int ProvinceId { get; set; }
        public string Name { get; set; } = null!;
        public string CP { get; set; } = null!;
        public int State { get; set; }
    }
}
