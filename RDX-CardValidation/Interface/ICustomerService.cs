using SampleCodeSnippet.RDX_Cardvalidation.Enums;
using SampleCodeSnippet.RDX_Cardvalidation.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleCodeSnippet.RDX_Cardvalidation.Interface {
    public interface ICustomerService {
        Task<CustomerResponse> GetCustomerDetails(string cardNumber, ECardType cardType);
    }
}
