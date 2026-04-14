using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using eShop.Application.DTOs.Payment.PaymentMethodDataType;
using eShop.Application.DTOs.Payment.Requests;
using eShop.Application.DTOs.Payment.Response;
using eShop.Application.Services.Interfaces.Orders;
using eShop.Core.Statics.Payments;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json.Linq;

namespace eShop.Application.Services.Implementation.Orders
{
    public class PaymentService : IPaymentService
    {
        private readonly string _apiKey;
        private readonly string _providerKey;
        private readonly string _baseUrl;
        private readonly IHttpClientFactory _httpClientFactory;

        public PaymentService(IHttpClientFactory httpClientFactory, IOptions<PaymentOptions> options)
        {
            _httpClientFactory = httpClientFactory;
            var confiig = options.Value;
            _apiKey = confiig.ApiKey;
            _providerKey = confiig.ProviderKey;
            _baseUrl = confiig.BaseUrl;
        }

        public async Task<IEnumerable<PaymentMethodDto>> GetPaymentMethodsAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/getPaymentmethods");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            request.Content = new StringContent(string.Empty, Encoding.UTF8, "application/json");
            var result = await client.SendAsync(request);

            if (!result.IsSuccessStatusCode)
                return null;

            var responseContent = await result.Content.ReadAsStringAsync();
            var response = JsonConvert.DeserializeObject<PaymentMethodResponseDto>(responseContent);

            return response!.Data;
        }

        public async Task<BasePaymentData> Pay(PaymentPayRequestDto paymentPayDto)
        {
            var client = _httpClientFactory.CreateClient();
            var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/invoiceInitPay");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

            if (paymentPayDto?.Customer != null)
            {
                paymentPayDto.Customer.Email = NormalizeEmail(paymentPayDto.Customer.Email);
            }

            var payload = JsonConvert.SerializeObject(paymentPayDto);
            request.Content = new StringContent(payload, Encoding.UTF8, "application/json");

            Console.WriteLine("Payment Request Data: " + payload);

            var result = await client.SendAsync(request);
            var responseContent = await result.Content.ReadAsStringAsync();

            if (!result.IsSuccessStatusCode)
            {
                Console.WriteLine("Fawaterk Error: " + responseContent);
                return null;
            }

            return PaymentType(paymentPayDto.PaymentMethodId, responseContent);
        }

        private BasePaymentData PaymentType(int PaymentMethodId, string ResponseContent)
        {
            var root = JObject.Parse(ResponseContent);
            var data = root["data"] as JObject ?? root;
            var paymentData = data["payment_data"] as JObject
                              ?? data["paymentData"] as JObject
                              ?? new JObject();

            int invoiceId = ReadInt(data, "invoice_id", "invoiceId");
            string invoiceKey = ReadString(data, "invoice_key", "invoiceKey");

            if (PaymentMethodId == 1)
            {
                return new PaymentData.PaymentPayResponseDataDto
                {
                    InvoiceId = invoiceId,
                    InvoiceKey = invoiceKey,
                    PaymentData = new PaymentData.PaymentPayResponseDataDto.PaymentDataDto
                    {
                        RedirectUrl = ReadString(paymentData, "redirectTo", "redirectUrl", "redirect_to")
                    }
                };
            }
            else if (PaymentMethodId == 2)
            {
                return new VisaPaymentDataDto.PaymentPayResponseDataDto
                {
                    InvoiceId = invoiceId,
                    InvoiceKey = invoiceKey,
                    PaymentData = new VisaPaymentDataDto.PaymentPayResponseDataDto.PaymentDataDto
                    {
                        RedirectUrl = ReadString(paymentData, "redirectTo", "redirectUrl", "redirect_to")
                    }
                };
            }
            else if (PaymentMethodId == 3)
            {
                return new FawryPaymentData.PaymentPayResponseDataDto
                {
                    InvoiceId = invoiceId,
                    InvoiceKey = invoiceKey,
                    PaymentData = new FawryPaymentData.PaymentPayResponseDataDto.PaymentDataDto
                    {
                        FawryCode = ReadString(paymentData, "fawryCode", "fawry_code", "code", "paymentCode"),
                        ExpireDate = ReadString(paymentData, "expireDate", "expire_date", "expiryDate")
                    }
                };
            }
            else if (PaymentMethodId == 4)
            {
                return new MobileWalletsPaymentData.PaymentPayResponseDataDto
                {
                    InvoiceId = invoiceId,
                    InvoiceKey = invoiceKey,
                    PaymentData = new MobileWalletsPaymentData.PaymentPayResponseDataDto.PaymentDataDto
                    {
                        MeezaReference = ReadString(paymentData, "meezaReference", "meeza_reference", "reference"),
                        MeezaQrCode = ReadString(paymentData, "meezaQrCode", "meeza_qr_code", "qrCode", "qr_code")
                    }
                };
            }
            else
            {
                throw new NotSupportedException("Unsupported payment provider.");
            }
        }

        private static string ReadString(JObject source, params string[] keys)
        {
            foreach (var key in keys)
            {
                var token = source[key];
                if (token != null && token.Type != JTokenType.Null)
                {
                    var value = token.ToString();
                    if (!string.IsNullOrWhiteSpace(value))
                        return value;
                }
            }
            return string.Empty;
        }

        private static int ReadInt(JObject source, params string[] keys)
        {
            foreach (var key in keys)
            {
                var token = source[key];
                if (token != null && token.Type != JTokenType.Null && int.TryParse(token.ToString(), out var parsed))
                    return parsed;
            }
            return 0;
        }

        private string NormalizeEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return email;

            email = email.Trim().ToLower();

            var parts = email.Split('@');
            if (parts.Length != 2)
                return email;

            string username = parts[0];
            string domain = parts[1];

            if (domain == "gmail.com" || domain == "googlemail.com")
            {
                username = username.Replace(".", "");

                if (username.Contains("+"))
                {
                    username = username.Split('+')[0];
                }
            }

            return $"{username}@{domain}";
        }
    }
}
