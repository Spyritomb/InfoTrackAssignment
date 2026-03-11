using System.Text.Json;
using Shared.Models;

namespace InfoTrackAssignmentUI.Helpers
{
    public class ScrapeMSHelper
    {
        private readonly HttpClient _httpClient;

        public ScrapeMSHelper(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseObject<List<Solicitor>>> GetSolicitorsByCountyAsync(string county, bool refreshData)
        {
            ResponseObject<List<Solicitor>> responseObject = new ResponseObject<List<Solicitor>>();
            try
            {
                string url = string.Format(Constants.SolicitorsEndpoint, county, refreshData);
                var response = await _httpClient.GetAsync(string.Format(Constants.SolicitorsEndpoint, county, refreshData));

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                //this could also become a method to aovid code duplication if we had more endpoints to call

                var json = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                responseObject.dto = JsonSerializer.Deserialize<List<Solicitor>>(json, options) ?? [];

                return responseObject;
            }
            catch (Exception ex)
            {
                responseObject.IsError = true;
                responseObject.ErrorMessage = ex.Message;
                return responseObject;

                //log
                //throw
            }
        }
    }
}
