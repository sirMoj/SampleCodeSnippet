using SampleCodeSnippet.IdempotentAPI.Model;
using SampleCodeSnippet.IdempotentAPI.Entities;
using SampleCodeSnippet.IdempotentAPI.Interfaces;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace SampleCodeSnippet.IdempotentAPI.Service {
    internal class PaymentService {

        private readonly IPaymentRepository _paymentRepository;
        private readonly IGenerateToken _generateToken;

        public PaymentService(IPaymentRepository paymentRepository, IGenerateToken generateToken) {
            _paymentRepository = paymentRepository;
            _generateToken = generateToken;
        }
        public async Task<PaymentResponseModel> PaymentAPIService(string Key, PaymentRequestModel request) {
            string requestHash = this._hashPaymentRequest(request);
            try {
                var paymentModel = this._initializeRequestModel(Key, request);
                var paymentResponseModel = await _paymentRepository.CreatePaymentTransaction(Key, requestHash, paymentModel);
                return new PaymentResponseModel() {
                    paymentReference = paymentResponseModel.paymentReference,
                    status = paymentResponseModel.status,
                };
            } catch (DbUpdateException ex) when (_IsUniqueConstraintViolation(ex)) {
                var idempotenRecord = await _paymentRepository.GetIdempotentRecord(Key);
                if (idempotenRecord.requestHash != requestHash) {
                    return new PaymentResponseModel() {
                        statuscode = 409,
                        message = "Payload does not match original request."
                    };
                }
                var paymentResponseModel = await _paymentRepository.GetPaymentResponse(Key);
                return new PaymentResponseModel() {
                    paymentReference = paymentResponseModel?.paymentReference,
                    status = paymentResponseModel?.status,
                };
            } catch (Exception ex) {
                return new PaymentResponseModel() {
                    statuscode = 503,
                    message = "Payment system is temporarily unavailable. Please retry shortly."
                };
            }
        }

        private PaymentModelTbl _initializeRequestModel(string IdempotencyKey, PaymentRequestModel request) {
            PaymentModelTbl paymentModel = new PaymentModelTbl() {
                paymentRef = "PAY-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss") + new Random().Next(99).ToString(),
                orderId = request.orderId,
                amount = request.amount,
            };
            return paymentModel;
        }

        private string _hashPaymentRequest(PaymentRequestModel request) {

            string normalized = $"{request.orderId}|{request.amount:F2}";
            byte[] inputBytes = Encoding.UTF8.GetBytes(normalized);
            byte[] hashByte = SHA256.HashData(inputBytes);
            return Convert.ToHexString(hashByte);
        }

        private bool _IsUniqueConstraintViolation(DbUpdateException ex) {
            return ex.InnerException switch {
                SqlException sqlEx => sqlEx.Number is 2601 or 2627,
                _ => false
            };
        }

    }
}
