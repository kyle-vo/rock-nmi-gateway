using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using rock.nmi.Models;

namespace rock.nmi.Services
{
    /// <summary>
    /// HTTP client for communicating with the NMI API
    /// </summary>
    public class NMIApiClient : IDisposable
    {
        private const string ProductionUrl = "https://secure.nmi.com/api/transact.php";
        private readonly string _apiUrl;
        private readonly HttpClient _httpClient;
        private bool _disposed = false;

        /// <summary>
        /// Initializes a new instance of the NMIApiClient
        /// </summary>
        /// <param name="testMode">Whether to use test mode</param>
        public NMIApiClient(bool testMode = false)
        {
            // NMI uses the same URL for both test and production, differentiated by the security key
            _apiUrl = ProductionUrl;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        /// <summary>
        /// Processes a transaction request
        /// </summary>
        public async Task<NMIResponse> ProcessTransactionAsync(NMIRequest request)
        {
            try
            {
                var content = new StringContent(
                    request.ToFormUrlEncoded(),
                    Encoding.UTF8,
                    "application/x-www-form-urlencoded"
                );

                var response = await _httpClient.PostAsync(_apiUrl, content);
                var responseString = await response.Content.ReadAsStringAsync();

                return NMIResponse.Parse(responseString);
            }
            catch (HttpRequestException ex)
            {
                return new NMIResponse
                {
                    Response = "3",
                    ResponseText = $"Network error: {ex.Message}",
                    RawData = new System.Collections.Generic.Dictionary<string, string>()
                };
            }
            catch (TaskCanceledException ex)
            {
                return new NMIResponse
                {
                    Response = "3",
                    ResponseText = $"Request timeout: {ex.Message}",
                    RawData = new System.Collections.Generic.Dictionary<string, string>()
                };
            }
            catch (Exception ex)
            {
                return new NMIResponse
                {
                    Response = "3",
                    ResponseText = $"Unexpected error: {ex.Message}",
                    RawData = new System.Collections.Generic.Dictionary<string, string>()
                };
            }
        }

        /// <summary>
        /// Processes a sale transaction
        /// </summary>
        public async Task<NMIResponse> SaleAsync(NMIRequest request)
        {
            request.Type = "sale";
            return await ProcessTransactionAsync(request);
        }

        /// <summary>
        /// Processes an authorization transaction
        /// </summary>
        public async Task<NMIResponse> AuthorizeAsync(NMIRequest request)
        {
            request.Type = "auth";
            return await ProcessTransactionAsync(request);
        }

        /// <summary>
        /// Captures a previously authorized transaction
        /// </summary>
        public async Task<NMIResponse> CaptureAsync(string transactionId, decimal? amount = null)
        {
            var request = new NMIRequest
            {
                Type = "capture",
                TransactionId = transactionId,
                Amount = amount
            };
            return await ProcessTransactionAsync(request);
        }

        /// <summary>
        /// Refunds a transaction
        /// </summary>
        public async Task<NMIResponse> RefundAsync(string transactionId, decimal? amount = null)
        {
            var request = new NMIRequest
            {
                Type = "refund",
                TransactionId = transactionId,
                Amount = amount
            };
            return await ProcessTransactionAsync(request);
        }

        /// <summary>
        /// Voids a transaction
        /// </summary>
        public async Task<NMIResponse> VoidAsync(string transactionId)
        {
            var request = new NMIRequest
            {
                Type = "void",
                TransactionId = transactionId
            };
            return await ProcessTransactionAsync(request);
        }

        /// <summary>
        /// Adds a customer to the vault
        /// </summary>
        public async Task<NMIResponse> AddCustomerVaultAsync(NMIRequest request)
        {
            request.CustomerVault = "add_customer";
            return await ProcessTransactionAsync(request);
        }

        /// <summary>
        /// Updates a customer in the vault
        /// </summary>
        public async Task<NMIResponse> UpdateCustomerVaultAsync(NMIRequest request)
        {
            request.CustomerVault = "update_customer";
            return await ProcessTransactionAsync(request);
        }

        /// <summary>
        /// Deletes a customer from the vault
        /// </summary>
        public async Task<NMIResponse> DeleteCustomerVaultAsync(string customerVaultId)
        {
            var request = new NMIRequest
            {
                CustomerVault = "delete_customer",
                CustomerVaultId = customerVaultId
            };
            return await ProcessTransactionAsync(request);
        }

        /// <summary>
        /// Disposes the HTTP client
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Disposes the HTTP client
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _httpClient?.Dispose();
                }
                _disposed = true;
            }
        }
    }
}
