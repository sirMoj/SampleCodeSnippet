using SampleCodeSnippet.IdempotentAPI.Entities;
using SampleCodeSnippet.IdempotentAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleCodeSnippet.IdempotentAPI.Interfaces {
    internal interface IPaymentRepository {
        Task<PaymentResponseModel> CreatePaymentTransaction(string idempotencyKey, string hashedRequest, PaymentModelTbl payment);
        Task<IdempotencyRecordsTbl> GetIdempotentRecord(string key);
        Task<PaymentResponseModel?> GetPaymentResponse(string key);
        Task<string> SavePaymentResponse(IdempotencyRecordsTbl idempotentModel);
    }
}
