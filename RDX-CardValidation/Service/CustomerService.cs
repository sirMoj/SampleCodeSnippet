using SampleCodeSnippet.RDX_Cardvalidation.Enums;
using SampleCodeSnippet.RDX_Cardvalidation.Interface;
using SampleCodeSnippet.RDX_Cardvalidation.Model;
using Newtonsoft.Json;

namespace SampleCodeSnippet.RDX_Cardvalidation.Service {
    public class CustomerService : ICustomerService {
        private readonly HttpClient _httpClient;

        public CustomerService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<CustomerResponse> GetCustomerDetails(
            string cardNumber,
            ECardType cardType) {
            string url = $"customers?cardNumber={cardNumber}&type={cardType}";

            try {
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return CreateErrorResponse("Unable to retrieve customer details.");

                string content = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<CustomerResponse>(content)
                       ?? CreateErrorResponse("Invalid response.");
            } catch {
                return CreateErrorResponse("Service unavailable.");
            }
        }

        private CustomerResponse CreateErrorResponse(string message) {
            return new CustomerResponse {
                Result = new Result {
                    Code = -1,
                    Description = message
                }
            };
        }
    }
}
