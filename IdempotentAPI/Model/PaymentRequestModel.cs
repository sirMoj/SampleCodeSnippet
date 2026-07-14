using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleCodeSnippet.IdempotentAPI.Model {
    public class PaymentRequestModel {
        public string orderId { get; set; } = null!;
        public decimal amount { get; set; }
    }
}
