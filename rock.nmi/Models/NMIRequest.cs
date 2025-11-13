using System;
using System.Collections.Generic;

namespace rock.nmi.Models
{
    /// <summary>
    /// Represents a request to the NMI API
    /// </summary>
    public class NMIRequest
    {
        /// <summary>
        /// Security key for authentication
        /// </summary>
        public string SecurityKey { get; set; }

        /// <summary>
        /// Transaction type (sale, auth, capture, refund, void, credit)
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Transaction amount in decimal format
        /// </summary>
        public decimal? Amount { get; set; }

        /// <summary>
        /// Credit card number
        /// </summary>
        public string CCNumber { get; set; }

        /// <summary>
        /// Card expiration date (MMYY format)
        /// </summary>
        public string CCExp { get; set; }

        /// <summary>
        /// Card verification value (CVV)
        /// </summary>
        public string CVV { get; set; }

        /// <summary>
        /// Customer vault ID for saved payment methods
        /// </summary>
        public string CustomerVaultId { get; set; }

        /// <summary>
        /// Billing ID for specific payment method in vault
        /// </summary>
        public string BillingId { get; set; }

        /// <summary>
        /// Transaction ID for capture, refund, or void operations
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// First name
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Last name
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Email address
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Billing address
        /// </summary>
        public string Address1 { get; set; }

        /// <summary>
        /// Billing address line 2
        /// </summary>
        public string Address2 { get; set; }

        /// <summary>
        /// Billing city
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Billing state
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// Billing ZIP code
        /// </summary>
        public string Zip { get; set; }

        /// <summary>
        /// Billing country
        /// </summary>
        public string Country { get; set; }

        /// <summary>
        /// Phone number
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Order description
        /// </summary>
        public string OrderDescription { get; set; }

        /// <summary>
        /// Order ID
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// Customer IP address
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// Custom fields for additional data
        /// </summary>
        public Dictionary<string, string> CustomFields { get; set; }

        // ACH/Check specific fields
        
        /// <summary>
        /// Bank account number
        /// </summary>
        public string CheckAccount { get; set; }

        /// <summary>
        /// Bank routing number
        /// </summary>
        public string CheckAba { get; set; }

        /// <summary>
        /// Account holder name
        /// </summary>
        public string CheckName { get; set; }

        /// <summary>
        /// Account type (checking or savings)
        /// </summary>
        public string AccountType { get; set; }

        /// <summary>
        /// Account holder type (business or personal)
        /// </summary>
        public string AccountHolderType { get; set; }

        /// <summary>
        /// Standard entry class code
        /// </summary>
        public string SecCode { get; set; }

        // Customer Vault specific fields

        /// <summary>
        /// Customer vault action (add_customer, update_customer, delete_customer)
        /// </summary>
        public string CustomerVault { get; set; }

        /// <summary>
        /// Converts the request to form-encoded string for NMI API
        /// </summary>
        public string ToFormUrlEncoded()
        {
            var parameters = new List<string>();

            AddParameter(parameters, "security_key", SecurityKey);
            AddParameter(parameters, "type", Type);
            AddParameter(parameters, "amount", Amount?.ToString("F2"));
            AddParameter(parameters, "ccnumber", CCNumber);
            AddParameter(parameters, "ccexp", CCExp);
            AddParameter(parameters, "cvv", CVV);
            AddParameter(parameters, "customer_vault_id", CustomerVaultId);
            AddParameter(parameters, "billing_id", BillingId);
            AddParameter(parameters, "transactionid", TransactionId);
            AddParameter(parameters, "first_name", FirstName);
            AddParameter(parameters, "last_name", LastName);
            AddParameter(parameters, "email", Email);
            AddParameter(parameters, "address1", Address1);
            AddParameter(parameters, "address2", Address2);
            AddParameter(parameters, "city", City);
            AddParameter(parameters, "state", State);
            AddParameter(parameters, "zip", Zip);
            AddParameter(parameters, "country", Country);
            AddParameter(parameters, "phone", Phone);
            AddParameter(parameters, "orderdescription", OrderDescription);
            AddParameter(parameters, "orderid", OrderId);
            AddParameter(parameters, "ipaddress", IpAddress);
            AddParameter(parameters, "checkaccount", CheckAccount);
            AddParameter(parameters, "checkaba", CheckAba);
            AddParameter(parameters, "checkname", CheckName);
            AddParameter(parameters, "account_type", AccountType);
            AddParameter(parameters, "account_holder_type", AccountHolderType);
            AddParameter(parameters, "sec_code", SecCode);
            AddParameter(parameters, "customer_vault", CustomerVault);

            if (CustomFields != null)
            {
                foreach (var field in CustomFields)
                {
                    AddParameter(parameters, field.Key, field.Value);
                }
            }

            return string.Join("&", parameters);
        }

        private void AddParameter(List<string> parameters, string key, string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                parameters.Add($"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(value)}");
            }
        }
    }
}
