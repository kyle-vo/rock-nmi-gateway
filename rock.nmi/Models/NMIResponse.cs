using System;
using System.Collections.Generic;
using System.Linq;

namespace rock.nmi.Models
{
    /// <summary>
    /// Represents a response from the NMI API
    /// </summary>
    public class NMIResponse
    {
        /// <summary>
        /// Response code (1 = approved, 2 = declined, 3 = error)
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// Response text/message
        /// </summary>
        public string ResponseText { get; set; }

        /// <summary>
        /// Authorization code
        /// </summary>
        public string AuthCode { get; set; }

        /// <summary>
        /// Transaction ID
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// AVS (Address Verification System) response
        /// </summary>
        public string AvsResponse { get; set; }

        /// <summary>
        /// CVV response
        /// </summary>
        public string CvvResponse { get; set; }

        /// <summary>
        /// Order ID
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// Transaction type
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Response code from processor
        /// </summary>
        public string ResponseCode { get; set; }

        /// <summary>
        /// Customer vault ID
        /// </summary>
        public string CustomerVaultId { get; set; }

        /// <summary>
        /// Billing ID
        /// </summary>
        public string BillingId { get; set; }

        /// <summary>
        /// Raw response data
        /// </summary>
        public Dictionary<string, string> RawData { get; set; }

        /// <summary>
        /// Indicates if the transaction was successful
        /// </summary>
        public bool IsSuccess => Response == "1";

        /// <summary>
        /// Indicates if the transaction was declined
        /// </summary>
        public bool IsDeclined => Response == "2";

        /// <summary>
        /// Indicates if there was an error
        /// </summary>
        public bool IsError => Response == "3";

        /// <summary>
        /// Parses the NMI API response string
        /// </summary>
        public static NMIResponse Parse(string responseString)
        {
            if (string.IsNullOrWhiteSpace(responseString))
            {
                return new NMIResponse
                {
                    Response = "3",
                    ResponseText = "Empty response from gateway",
                    RawData = new Dictionary<string, string>()
                };
            }

            var response = new NMIResponse
            {
                RawData = new Dictionary<string, string>()
            };

            // Parse URL-encoded response
            var pairs = responseString.Split('&');
            foreach (var pair in pairs)
            {
                var parts = pair.Split('=');
                if (parts.Length == 2)
                {
                    var key = Uri.UnescapeDataString(parts[0]);
                    var value = Uri.UnescapeDataString(parts[1]);
                    response.RawData[key] = value;

                    // Map common fields
                    switch (key.ToLower())
                    {
                        case "response":
                            response.Response = value;
                            break;
                        case "responsetext":
                            response.ResponseText = value;
                            break;
                        case "authcode":
                            response.AuthCode = value;
                            break;
                        case "transactionid":
                            response.TransactionId = value;
                            break;
                        case "avsresponse":
                            response.AvsResponse = value;
                            break;
                        case "cvvresponse":
                            response.CvvResponse = value;
                            break;
                        case "orderid":
                            response.OrderId = value;
                            break;
                        case "type":
                            response.Type = value;
                            break;
                        case "response_code":
                            response.ResponseCode = value;
                            break;
                        case "customer_vault_id":
                            response.CustomerVaultId = value;
                            break;
                        case "billing_id":
                            response.BillingId = value;
                            break;
                    }
                }
            }

            return response;
        }

        /// <summary>
        /// Gets a custom field value from the raw response data
        /// </summary>
        public string GetCustomField(string fieldName)
        {
            return RawData != null && RawData.ContainsKey(fieldName) 
                ? RawData[fieldName] 
                : null;
        }

        public override string ToString()
        {
            return $"Response: {Response}, Text: {ResponseText}, TransactionId: {TransactionId}";
        }
    }
}
