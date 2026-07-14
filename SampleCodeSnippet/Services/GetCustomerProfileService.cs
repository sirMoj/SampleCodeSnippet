using CustomerOnboarding.Model;
using CustomerOnboarding.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SampleCodeSnippet.CustomerRiskonboarding.Entities;

namespace CustomerOnboarding.Services {
    internal class GetCustomerProfileService {
        private readonly GetCustomerProfileRepository _getCustomerProfile;
        private readonly ILogger<GetCustomerProfileService> _logger;
        public GetCustomerProfileService(
            GetCustomerProfileRepository getCustomerProfileRepository,
            ILogger<GetCustomerProfileService> logger) { 
            _getCustomerProfile = getCustomerProfileRepository;
            _logger = logger;
       }

        public async Task<CustomerProfileModel> GetCustomerProfileServiceAsync(CustomerRequestModel request) {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.CustomerName))
                throw new ArgumentException("Customer name is required.");

            try {
                var customer = await _getCustomerProfile.GetProfileModelAsync(request.CustomerNumber);

                if (customer == null)
                    throw new KeyNotFoundException("Customer profile not found.");

                return new CustomerProfileModel {
                    CustomerName = customer.CustomerName,
                    RiskScore = customer.RiskScore,
                    RiskLevel = customer.RiskLevel
                };
            } catch (Exception ex) {
                _logger.LogError(ex, "Error retrieving customer profile.");

                throw;
            }
        }
    }
}
