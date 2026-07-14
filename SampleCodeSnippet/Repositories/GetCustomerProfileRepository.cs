using CustomerOnboarding.Entities;
using CustomerOnboarding.Model;
using Microsoft.EntityFrameworkCore;
using SampleCodeSnippet.RDX_Cardvalidation.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerOnboarding.Repositories {
    internal class GetCustomerProfileRepository {
        private readonly AMLDBContext _context;

        public GetCustomerProfileRepository(AMLDBContext context) {
            _context = context;
        }


        public async Task<CustomerProfileModel> GetProfileModelAsync(string CustomerNumber) {
            var customer = await _context.customerProfilingTbl
                .FirstOrDefaultAsync(x => x.CustomerNumber == CustomerNumber);

            if (customer == null) {
                return null;
            }

            return new CustomerProfileModel {
                CustomerName = customer.CustomerName,
                RiskScore = customer.RiskScore,
                RiskLevel = customer.RiskLevel
            };
        }
    }

    }
}
