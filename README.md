# NMI Payment Gateway for Rock RMS

This plugin integrates NMI (Network Merchants Inc.) payment processing with Rock RMS, enabling churches and organizations to process credit card transactions, ACH payments, and saved payment methods through the NMI gateway.

## Features

- **Credit Card Processing**: Process one-time and recurring credit card payments
- **ACH Support**: Handle bank account (ACH) transactions
- **Tokenization**: Securely store payment methods using NMI's Customer Vault
- **Transaction Types**: Support for Sale, Authorization, Capture, Refund, and Void operations
- **Test Mode**: Built-in support for sandbox testing
- **3D Secure**: Optional 3D Secure authentication support

## Prerequisites

Before installing this plugin, you need:

1. **Rock RMS Installation**: Version 12.0 or higher
2. **NMI Account**: Active NMI merchant account
3. **API Credentials**: Security key from your NMI account

## Getting NMI API Credentials

1. Log into your [NMI Merchant Portal](https://secure.nmi.com/merchants/login.php)
2. Navigate to **Settings** > **Security Keys**
3. Click **Add Key** and select:
   - **Key Type**: Private Key
   - **Permissions**: Select appropriate permissions for transaction processing
4. Copy the generated Security Key (you'll need this for Rock RMS configuration)

For testing:
- Use the [NMI Test Environment](https://test.transactiongateway.com)
- Create test security keys from the test portal

## Installation

### Option 1: Manual Installation

1. **Build the Plugin**:
   ```bash
   cd rock.nmi
   dotnet build --configuration Release
   ```

2. **Deploy Files**:
   - Copy `rock.nmi.dll` from `bin\Release\net472\` to your Rock RMS installation's `RockWeb\Bin\` folder
   - Copy `rock.nmi.pdb` (for debugging) if needed

3. **Restart IIS**:
   ```powershell
   iisreset
   ```

### Option 2: Rock Package Manager

1. Create a `.plugin` package following Rock's plugin packaging guidelines
2. Upload through Rock's Admin Tools > System Settings > Plugin Manager

## Configuration

### 1. Add Payment Gateway in Rock RMS

1. Log into Rock RMS as an administrator
2. Navigate to **Admin Tools** > **System Settings** > **Financial Gateways**
3. Click the **+** button to add a new gateway
4. Fill in the details:
   - **Name**: NMI Gateway (or your preferred name)
   - **Description**: NMI Payment Gateway
   - **Gateway Type**: Select `NMI` from the dropdown
   - **Active**: Check this box

### 2. Configure Gateway Settings

After selecting the NMI gateway type, configure these attributes:

| Attribute | Description | Required |
|-----------|-------------|----------|
| **Security Key** | Your NMI Private Security Key | Yes |
| **Test Mode** | Enable for sandbox/testing | No |
| **Mode** | Gateway mode (defaults to "gateway") | No |
| **Transaction Type** | Default transaction type (sale/auth) | No |

**Example Configuration**:
```
Security Key: your-security-key-here
Test Mode: Checked (for testing) or Unchecked (for production)
Mode: gateway
Transaction Type: sale
```

### 3. Test the Connection

1. Navigate to **Finance** > **Batches**
2. Create a test transaction using the configured gateway
3. Use NMI test card numbers for testing:
   - **Visa**: 4111111111111111
   - **Mastercard**: 5431111111111111
   - **Amex**: 341111111111111
   - **CVV**: Any 3-4 digits
   - **Expiry**: Any future date

## Usage

### Processing Payments

Once configured, the NMI gateway can be used anywhere in Rock RMS that accepts payments:

1. **Event Registrations**: Select NMI gateway for event payment processing
2. **Contributions**: Process one-time or recurring donations
3. **Scheduled Transactions**: Set up recurring payments

### Saved Payment Methods

The plugin supports NMI's Customer Vault for storing payment methods securely:

1. When a person saves their payment method, it's tokenized in NMI
2. The token is stored in Rock RMS (not the actual card data)
3. Future transactions use the token for PCI-compliant processing

### Transaction Types

The gateway supports these transaction types:

- **Sale**: Immediately capture funds
- **Authorization**: Reserve funds for later capture
- **Capture**: Capture previously authorized funds
- **Refund**: Return funds to the customer
- **Void**: Cancel a transaction before settlement

## API Documentation

This plugin integrates with NMI's Transaction API:

- **Endpoint**: `https://secure.nmi.com/api/transact.php`
- **Test Endpoint**: `https://secure.nmi.com/api/transact.php` (use test keys)
- **Documentation**: [NMI API Reference](https://docs.nmi.com/reference/transactions-processing)
- **Authentication**: [Security Keys Guide](https://docs.nmi.com/reference/authentication)

## Troubleshooting

### Common Issues

**1. "Invalid Security Key" Error**
- Verify the security key is correct
- Ensure you're using a Private Key (not Public)
- Check if you're using the right key for test/production mode

**2. Transactions Failing**
- Verify Test Mode is enabled when using test credentials
- Check NMI account is active and properly configured
- Review Rock RMS exception logs: Admin Tools > System Settings > Exception List

**3. Saved Payment Methods Not Working**
- Ensure Customer Vault is enabled in your NMI account
- Verify the security key has Customer Vault permissions

### Logging

Enable detailed logging:

1. In Rock RMS, go to **Admin Tools** > **System Settings** > **System Configuration**
2. Set log level to **Debug** for detailed transaction logs
3. Check logs in **Admin Tools** > **System Settings** > **Exception List**

### Support Resources

- **NMI Documentation**: https://docs.nmi.com/
- **NMI Support**: Contact your NMI account representative
- **Rock RMS Community**: https://community.rockrms.com/
- **GitHub Issues**: Report issues in this repository

## Development

### Building from Source

```bash
# Clone the repository
git clone [your-repo-url]

# Navigate to project
cd NMIxROCKSRMS/rock.nmi

# Restore dependencies
dotnet restore

# Build
dotnet build

# Run tests (if available)
dotnet test
```

### Project Structure

```
rock.nmi/
├── Gateway/
│   └── NMI.cs                 # Main gateway implementation
├── Models/
│   ├── NMIRequest.cs          # API request models
│   ├── NMIResponse.cs         # API response models
│   └── NMITransaction.cs      # Transaction data models
├── Services/
│   └── NMIApiClient.cs        # HTTP client for NMI API
└── rock.nmi.csproj            # Project file
```

### Testing

When developing:

1. Use NMI's test environment
2. Never use real credit card numbers in development
3. Test all transaction types (sale, auth, capture, refund, void)
4. Test error handling and edge cases

### Contributing

Contributions are welcome! Please:

1. Fork the repository
2. Create a feature branch
3. Write tests for new functionality
4. Submit a pull request

## Security

- **Never commit API keys**: Use Rock's encrypted attribute storage
- **PCI Compliance**: This plugin doesn't store card data; all sensitive data is handled by NMI
- **SSL Required**: Always use HTTPS in production
- **Key Rotation**: Regularly rotate your NMI security keys

## License

This plugin is provided as-is. Please check with your organization's legal team regarding licensing requirements.

## Version History

### Version 1.0.0
- Initial release
- Support for credit card and ACH transactions
- Customer Vault integration
- Test mode support
- Standard transaction types (sale, auth, capture, refund, void)

## Additional Resources

- [NMI API Documentation](https://docs.nmi.com/reference/getting-started)
- [Rock RMS Developer Documentation](https://community.rockrms.com/developer)
- [Rock RMS Financial Gateway Guide](https://community.rockrms.com/documentation/bookcontent/7)
- [NMI Test Card Numbers](https://docs.nmi.com/reference/testing-methods)

## Contact

For questions or support:
- Create an issue in this repository
- Contact your Rock RMS support provider
- Reach out to NMI support for gateway-specific questions
