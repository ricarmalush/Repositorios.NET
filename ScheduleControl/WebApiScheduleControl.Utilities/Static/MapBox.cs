using Newtonsoft.Json.Linq;

namespace WebApiScheduleControl.Utilities.Static
{
    public static class MapBox
    {
        public static async Task<string> GetAddressAsync(double latitude, double longitude)
        {
            var address = (string?)null; 
            string url = "https://api.mapbox.com/search/geocode/v6/reverse?longitude=-0.3797&latitude=39.4739&access_token=pk.eyJ1Ijoic2hsdXBlYW4iLCJhIjoiY20wMTg4aWp4MXhuMDJqc2RhMmRuampsaSJ9.w-7wu2d_7kLohEGhD0mIbQ";       

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string jsonResult = await response.Content.ReadAsStringAsync();
                    JObject jsonObject = JObject.Parse(jsonResult);
                    var features = jsonObject["features"];

                    address = features?[0]?["place_name"]?.ToString();
                }              
            }
            return address ?? "Dirección no encontrada";
        }

        public static async Task<(double Latitude, double Longitude)> GetLongLatAsync(string province, string community, string street)
        {
            double longitude = 0;
            double latitude = 0;
        
            string combined = $"{province} {community} {street}";
            string url = $"https://api.mapbox.com/geocoding/v5/mapbox.places/{Uri.EscapeDataString(combined)}.json?access_token={AccessTokenMapBox.access_Token}";

            HttpClient client = new HttpClient();

            // Realiza la solicitud GET
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string jsonResult = await response.Content.ReadAsStringAsync();
            JObject jsonObject = JObject.Parse(jsonResult);

            // Obtiene las coordenadas
            var features = jsonObject["features"]?[0];
            if (features != null)
            {
               longitude = features["center"]?[0]?.ToObject<double>() ?? 0;
               latitude = features["center"]?[1]?.ToObject<double>() ?? 0;
            }
            return (latitude, longitude);
        }


    }
}
    



