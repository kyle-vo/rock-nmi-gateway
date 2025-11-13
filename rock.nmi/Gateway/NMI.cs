using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using Rock;
using Rock.Attribute;
using Rock.Financial;
using Rock.Model;
using rock.nmi.Models;
using rock.nmi.Services;

namespace Rock.NMI.Gateway
{
    /// <summary>
    /// NMI Payment Gateway for Rock RMS - Working Version
    /// </summary>
    [Description("NMI Payment Gateway")]
    [Export(typeof(GatewayComponent))]
    [ExportMetadata("ComponentName", "NMI")]
    
    [TextField(
        "Security Key",
        Description = "Your NMI Private Security Key from Settings > Security Keys",
        IsRequired = true,
        Key = "SecurityKey",
        Order = 0)]
    
    [BooleanField(
        "Test Mode",
        Description = "Enable test mode for sandbox testing",
        DefaultBooleanValue = false,
        Key = "TestMode",
        Order = 1)]
    
    [CustomDropdownListField(
        "Transaction Type",
        Description = "The default transaction type for new transactions",
        ListSource = "sale^Sale,auth^Authorization",
        DefaultValue = "sale",
        IsRequired = true,
        Key = "TransactionType",
        Order = 2)]
    
    public class NMI : GatewayComponent
    {
        private bool ParseBoolean(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            return value.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("1") ||
                   value.Equals("yes", StringComparison.OrdinalIgnoreCase);
        }

        public override FinancialTransaction Charge(
            FinancialGateway financialGateway,
            PaymentInfo paymentInfo,
            out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var securityKey = financialGateway.GetAttributeValue("SecurityKey");
                var testMode = ParseBoolean(financialGateway.GetAttributeValue("TestMode"));
                var transactionType = financialGateway.GetAttributeValue("TransactionType");

                using (var client = new NMIApiClient(testMode))
                {
                    var request = new NMIRequest
                    {
                        SecurityKey = securityKey,
                        Type = !string.IsNullOrWhiteSpace(transactionType) ? transactionType : "sale",
                        Amount = paymentInfo.Amount,
                        OrderDescription = paymentInfo.Description,
                        IpAddress = paymentInfo.IPAddress
                    };

                    // Add payment details
                    if (paymentInfo is CreditCardPaymentInfo ccInfo)
                    {
                        request.CCNumber = ccInfo.Number;
                        request.CCExp = ccInfo.ExpirationDate.ToString("MMyy");
                        request.CVV = ccInfo.Code;
                        request.FirstName = paymentInfo.FirstName;
                        request.LastName = paymentInfo.LastName;
                    }
                    else if (paymentInfo is ACHPaymentInfo achInfo)
                    {
                        request.CheckAccount = achInfo.BankAccountNumber;
                        request.CheckAba = achInfo.BankRoutingNumber;
                        request.CheckName = $"{paymentInfo.FirstName} {paymentInfo.LastName}".Trim();
                        request.AccountType = achInfo.AccountType == BankAccountType.Checking ? "checking" : "savings";
                        request.AccountHolderType = "personal";
                    }

                    var response = client.ProcessTransactionAsync(request).Result;

                    if (response.IsSuccess)
                    {
                        return new FinancialTransaction
                        {
                            TransactionCode = response.TransactionId,
                            ForeignKey = response.OrderId
                        };
                    }
                    else
                    {
                        errorMessage = response.ResponseText;
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return null;
            }
        }

        public override FinancialTransaction Authorize(
            FinancialGateway financialGateway,
            PaymentInfo paymentInfo,
            out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var securityKey = financialGateway.GetAttributeValue("SecurityKey");
                var testMode = ParseBoolean(financialGateway.GetAttributeValue("TestMode"));

                using (var client = new NMIApiClient(testMode))
                {
                    var request = new NMIRequest
                    {
                        SecurityKey = securityKey,
                        Type = "auth",
                        Amount = paymentInfo.Amount
                    };

                    if (paymentInfo is CreditCardPaymentInfo ccInfo)
                    {
                        request.CCNumber = ccInfo.Number;
                        request.CCExp = ccInfo.ExpirationDate.ToString("MMyy");
                        request.CVV = ccInfo.Code;
                    }

                    var response = client.ProcessTransactionAsync(request).Result;

                    if (response.IsSuccess)
                    {
                        return new FinancialTransaction
                        {
                            TransactionCode = response.TransactionId,
                            ForeignKey = response.OrderId
                        };
                    }
                    else
                    {
                        errorMessage = response.ResponseText;
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return null;
            }
        }

        public override FinancialTransaction Credit(
            FinancialTransaction transaction,
            decimal amount,
            string comment,
            out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var gateway = transaction.FinancialGateway;
                if (gateway == null)
                {
                    errorMessage = "Gateway not found";
                    return null;
                }

                var securityKey = gateway.GetAttributeValue("SecurityKey");
                var testMode = ParseBoolean(gateway.GetAttributeValue("TestMode"));

                using (var client = new NMIApiClient(testMode))
                {
                    var request = new NMIRequest
                    {
                        SecurityKey = securityKey,
                        Type = "refund",
                        TransactionId = transaction.TransactionCode,
                        Amount = amount
                    };

                    var response = client.ProcessTransactionAsync(request).Result;

                    if (response.IsSuccess)
                    {
                        return new FinancialTransaction
                        {
                            TransactionCode = response.TransactionId
                        };
                    }
                    else
                    {
                        errorMessage = response.ResponseText;
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return null;
            }
        }

        public override string GetReferenceNumber(
            FinancialTransaction transaction,
            out string errorMessage)
        {
            errorMessage = string.Empty;
            return transaction?.TransactionCode;
        }

        public override string GetReferenceNumber(
            FinancialScheduledTransaction scheduledTransaction,
            out string errorMessage)
        {
            errorMessage = string.Empty;
            return scheduledTransaction?.GatewayScheduleId;
        }

        public override bool UpdateScheduledPayment(
            FinancialScheduledTransaction scheduledTransaction,
            PaymentInfo paymentInfo,
            out string errorMessage)
        {
            errorMessage = "Not implemented";
            return false;
        }

        public override bool CancelScheduledPayment(
            FinancialScheduledTransaction scheduledTransaction,
            out string errorMessage)
        {
            errorMessage = "Not implemented";
            return false;
        }

        public override bool GetScheduledPaymentStatus(
            FinancialScheduledTransaction scheduledTransaction,
            out string errorMessage)
        {
            errorMessage = "Not implemented";
            return false;
        }

        public override FinancialScheduledTransaction AddScheduledPayment(
            FinancialGateway financialGateway,
            PaymentSchedule schedule,
            PaymentInfo paymentInfo,
            out string errorMessage)
        {
            errorMessage = "Not implemented";
            return null;
        }

        public override bool ReactivateScheduledPayment(
            FinancialScheduledTransaction scheduledTransaction,
            out string errorMessage)
        {
            errorMessage = "Not implemented";
            return false;
        }

        public override List<Payment> GetPayments(
            FinancialGateway financialGateway,
            DateTime startDate,
            DateTime endDate,
            out string errorMessage)
        {
            errorMessage = "Not implemented";
            return null;
        }
    }
}
