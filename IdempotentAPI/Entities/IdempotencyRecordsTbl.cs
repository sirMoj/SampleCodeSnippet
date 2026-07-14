using SampleCodeSnippet.IdempotentAPI.Model;

namespace SampleCodeSnippet.IdempotentAPI.Entities {
    public class IdempotencyRecordsTbl {
        public int Id { get; set; }
        public string idempotencyKey { get; set; } = string.Empty;
        public string requestHash { get; set; } = null!;
        public PaymentResponseModel paymentResponseBody { get; set; } = null!;
        public PaymentModelTbl paymentModel { get; set; } = null!;
        public DateTime? createdDate { get; set; }
    }
}