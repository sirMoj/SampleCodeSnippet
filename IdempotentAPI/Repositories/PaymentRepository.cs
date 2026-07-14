using SampleCodeSnippet.IdempotentAPI.Model;
using SampleCodeSnippet.IdempotentAPI.Entities;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace SampleCodeSnippet.IdempotentAPI.Repositories {
    internal class PaymentRepository {

        private readonly PaymentDbContext _context;
        public PaymentRepository(PaymentDbContext context) {
            _context = context;
        }

        public async Task<PaymentResponseModel> CreatePaymentTransaction(string idempotencyKey, string hashedRequest, PaymentModelTbl payment) {
            IdempotencyRecordsTbl idempotencyRecordsModel = new IdempotencyRecordsTbl() {
                idempotencyKey = idempotencyKey,
                requestHash = hashedRequest,
                paymentResponseBody = new PaymentResponseModel() {
                    paymentReference = payment.paymentRef,
                    status = "success"
                },
                paymentModel = payment,
                createdDate = DateTime.Now
            };
            using var transaction = _context.Database.BeginTransaction();
            var IdempotentIsCreated = await _context.idempotencyRecords.AddAsync(idempotencyRecordsModel);
            int result = await _context.SaveChangesAsync();
            transaction.Commit();
            return result > 0 ? idempotencyRecordsModel.paymentResponseBody : null!;
        }

        public async Task<IdempotencyRecordsTbl> GetIdempotentRecord(string key) {
            var idempotentModel = await _context.idempotencyRecords.FirstOrDefaultAsync(i => i.idempotencyKey == key);
            return idempotentModel != null ? idempotentModel : null!;
        }

        public async Task<PaymentResponseModel?> GetPaymentResponse(string key) {
            var record = await _context.idempotencyRecords
                .Include(i => i.paymentResponseBody)
                .FirstOrDefaultAsync(i => i.idempotencyKey == key);
            if (record == null || record.paymentResponseBody == null) {
                return null;
            } else {
                return record.paymentResponseBody;
            }
        }
    }
}
