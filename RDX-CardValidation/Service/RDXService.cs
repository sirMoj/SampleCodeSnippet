using SampleCodeSnippet.RDX_Cardvalidation.Enums;
using SampleCodeSnippet.RDX_Cardvalidation.Interface;
using SampleCodeSnippet.RDX_Cardvalidation.Model;
using System.Text.RegularExpressions;
namespace SampleCodeSnippet
{
    public class RDXService
    {

        private readonly ICustomerService _customerService;

        public RDXService(ICustomerService customerService) {
            _customerService = customerService;
        }

        public async Task<StepupResponseModel> StepUpAsync(StepupRequestModel request) {
            var response = CreateResponse(request);

            string cardNumber = NormalizeCardNumber(request.PaymentInfo.CardNumber);

            if (!IsAuthorized(cardNumber))
                return SetErrorResponse(response, "Card not allowed");

            var accountType = GetCardType(cardNumber, request.PaymentInfo.CardType);

            if (accountType == ECardType.NotApplicable)
                return SetErrorResponse(response, "Card is not supported");

            try {
                var customer = await _customerService.GetCustomerDetails(cardNumber, accountType);

                if (customer.Result.Code != 0)
                    return SetErrorResponse(response, "Unable to retrieve customer details");

                if (string.IsNullOrWhiteSpace(customer.Customer.MobilePhone))
                    return SetErrorResponse(response, "Mobile number is required");

                response.Reason = "Success";
                response.Status = "SUCCESS";
            } catch {
                return SetErrorResponse(response, "Unexpected system error");
            }

            return response;
        }

        private StepupResponseModel CreateResponse(StepupRequestModel request) {
            return new StepupResponseModel {
                Status = "PENDING"
            };
        }

        private bool IsAuthorized(string cardNumber) {
            return cardNumber.Length >= 16;
        }

        private ECardType GetCardType(string cardNumber, string cardType) {
            if (cardType.Equals("Credit", StringComparison.OrdinalIgnoreCase))
                return ECardType.Credit;

            if (cardType.Equals("Debit", StringComparison.OrdinalIgnoreCase))
                return ECardType.Debit;

            return ECardType.NotApplicable;
        }

        private string NormalizeCardNumber(string cardNumber) {
            return Regex.Replace(cardNumber, @"[-\s]", "");
        }

        private StepupResponseModel SetErrorResponse(
            StepupResponseModel response,
            string reason) {
            response.Status = "FAILED";
            response.Reason = reason;
            return response;
        }

    }
}
