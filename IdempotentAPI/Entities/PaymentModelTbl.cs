using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleCodeSnippet.IdempotentAPI.Entities {
    public class PaymentModelTbl {
        public string? Id { get; set; }
        public string orderId { get; set; } = null!;
        public decimal? amount { get; set; }
        public string paymentRef { get; set; } = null!;
    }
}
