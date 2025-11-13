# Configuration Guide

## Quick Reference

**Minimum Configuration:**
1. Deploy `rock.nmi.dll` to Rock's Bin folder
2. Add Financial Gateway in Rock with NMI security key
3. Set Test Mode (on for sandbox, off for production)
4. Save and test

**Production Ready:** This plugin has been tested and verified. See QUICKSTART.md for installation steps.

---

## NMI Account Setup

### 1. Create NMI Account

**For Testing:**
1. Visit https://guide.nmi.com/
2. Create a test merchant account
3. Verify email and login

**For Production:**
1. Contact NMI or an authorized reseller
2. Complete merchant application
3. Receive account credentials

### 2. Generate Security Keys

**In NMI Portal:**
1. Login to merchant portal
2. Navigate to **Settings** → **Security Keys**
3. Click **Add Key**
4. Configure key:
   - **Key Type**: Private Key
   - **Permissions**: Check these:
     - ✓ Transaction Processing
     - ✓ Customer Vault
     - ✓ Query Transactions
   - **IP Restrictions**: Optional (leave blank for testing)
5. Click **Generate Key**
6. **Copy the security key** (you won't see it again!)
7. Save it securely

### 3. Configure Gateway Settings

**Optional Settings in NMI Portal:**

**Security Settings:**
- Settings → Security → SSL Required: Enable
- Settings → Security → CVV Required: Enable (recommended)
- Settings → Security → AVS: Enable address verification

**Customer Vault:**
- Settings → Customer Vault → Enable Customer Vault: ✓
- Settings → Customer Vault → Allow Vault Cards: ✓

**Billing:**
- Settings → Billing → Currency: USD (or your currency)
- Settings → Billing → Time Zone: Your timezone

## Rock RMS Configuration

### 1. Add Financial Gateway

**Navigation:**
Admin Tools → System Settings → Financial Gateways → **+** (Add)

**Basic Settings:**
```
Name: NMI Gateway
Description: NMI Payment Processing
Gateway Type: NMI
Active: ✓
```

### 2. Gateway Attributes

**Security Key** (Required)
```
Your NMI Private Security Key
Example: 2F822Rw39fx762MaV7Yy86jXGTC7sCXy
```

**Test Mode** (Optional)
```
☐ Unchecked: Production mode (live transactions)
✓ Checked: Test mode (test transactions)
```
- Use test mode with test security keys
- Uncheck for production with production keys

**Mode** (Optional)
```
Default: gateway
```
Leave as default unless instructed by NMI support.

**Transaction Type** (Required)
```
Options:
- sale: Immediate charge (recommended for most cases)
- auth: Authorization only (charge later with capture)

Default: sale
```

Use "sale" for:
- Donations
- One-time payments
- Registrations

Use "auth" for:
- Events with refund policies
- Payments requiring approval
- Variable amounts (authorize max, capture actual)

### 3. Save and Test

1. Click **Save**
2. Note the Gateway ID
3. Test with a transaction

## Gateway Usage Configuration

### Assign to Batch

**For Manual Entry:**
1. Finance → Batches
2. Edit or create batch
3. Set **Financial Gateway**: NMI Gateway
4. Save

### Event Registrations

**For Event Payments:**
1. Tools → Event Registration
2. Edit registration template
3. Registrations Tab → Forms
4. Edit form → Registration Attributes
5. Add/Edit payment attribute
6. Set **Gateway**: NMI Gateway
7. Save

### Contribution Pages

**For Online Giving:**
1. Finance → Contribution Pages
2. Edit or create page
3. Financial Gateway: NMI Gateway
4. Save and publish

### Scheduled Transactions

**For Recurring Giving:**
1. Finance → Scheduled Transactions
2. The NMI gateway automatically handles:
   - Storing payment methods in Customer Vault
   - Processing on scheduled dates
   - Updating/canceling schedules

## Testing Configuration

### Test Transaction Checklist

- [ ] Gateway created in Rock RMS
- [ ] Test Mode enabled
- [ ] Test security key entered
- [ ] Gateway set as active
- [ ] IIS restarted (if recently deployed)

### Run Test Transaction

**Using Finance Tools:**
1. Finance → Batches → **+** New Transaction
2. Select NMI Gateway
3. Enter test card: 4111111111111111
4. Expiry: Any future date (e.g., 12/25)
5. CVV: Any 3 digits (e.g., 999)
6. Amount: $1.00
7. Process

**Expected Result:**
- Status: Success
- Transaction code appears
- Check NMI portal for matching transaction

### Verify in NMI Portal

1. Login to NMI test portal
2. Navigate to Transactions
3. Find the test transaction
4. Verify:
   - Amount matches
   - Status is approved
   - Transaction ID matches Rock

### Test Saved Payment Methods

1. Create a test person in Rock
2. Go to person profile → Contributions
3. Add saved account
4. Enter test card information
5. Save
6. Process payment using saved account
7. Verify transaction success

## Production Deployment

### Pre-Production Checklist

- [ ] All test transactions successful
- [ ] Error handling verified
- [ ] Saved payment methods tested
- [ ] Refunds tested
- [ ] Production NMI account activated
- [ ] Production security key generated
- [ ] PCI compliance requirements met
- [ ] SSL certificate valid on Rock site
- [ ] Backup of configuration made

### Switch to Production

1. **Get Production Credentials:**
   - Login to production NMI portal
   - Generate new Private Security Key
   - Save key securely

2. **Update Rock Gateway:**
   - Edit NMI Gateway in Rock
   - Replace security key with production key
   - **Uncheck** Test Mode
   - Save changes

3. **Test with Small Real Transaction:**
   - Process $1.00 real transaction
   - Verify in production NMI portal
   - Void/refund the test transaction

4. **Monitor First Transactions:**
   - Check exception logs
   - Verify transactions in NMI portal
   - Test all payment flows

## Security Best Practices

### Key Management
- [ ] Store keys in secure password manager
- [ ] Limit who has access to keys
- [ ] Rotate keys periodically (every 90 days)
- [ ] Use IP restrictions if possible
- [ ] Monitor key usage in NMI portal

### Rock RMS Security
- [ ] Use SSL/HTTPS only
- [ ] Limit financial gateway edit permissions
- [ ] Enable Rock security logging
- [ ] Regular Rock RMS updates
- [ ] Backup gateway configuration

### Compliance
- [ ] Ensure PCI DSS compliance
- [ ] Regular security audits
- [ ] Staff training on payment handling
- [ ] Document payment processes
- [ ] Incident response plan

## Troubleshooting Configuration

### Gateway Not Appearing

**Problem**: Gateway type "NMI" not in dropdown

**Solution**:
1. Verify `rock.nmi.dll` in Bin folder
2. Restart IIS: `iisreset`
3. Check Rock exception logs
4. Rebuild and redeploy if needed

### Invalid Security Key Error

**Problem**: All transactions fail with invalid key

**Solutions**:
- Verify key copied correctly (no spaces)
- Check key type is Private (not Public)
- Verify Test Mode matches key environment
- Generate new key if needed
- Check key hasn't been deleted in NMI portal

### Transactions Declining

**Problem**: Test cards declining

**Solutions**:
- Verify using correct test card numbers
- Check Test Mode is enabled
- Verify test account is active
- Try different test amount
- Check NMI test account status

## Advanced Configuration

### Custom Transaction Fields

Add custom data to transactions:

```csharp
// In Rock workflow or custom block
var gateway = financialGateway.GetGatewayComponent();
paymentInfo.AdditionalParameters = new Dictionary<string, string>
{
    { "custom_field_1", "value1" },
    { "order_id", "ROCK-12345" }
};
```

### Webhook Configuration

For real-time notifications:

1. In NMI Portal: Settings → Webhooks
2. Add webhook URL: `https://yourrock.org/Webhooks/NMI.ashx`
3. Select events to monitor
4. Save and test

### Multi-Currency Support

If processing multiple currencies:

1. Configure in NMI account
2. Set default currency in gateway attributes
3. Pass currency in transaction:
```csharp
paymentInfo.CurrencyTypeValue = DefinedValueCache.Get(currencyGuid);
```

## Support Resources

- **NMI Support**: support@nmi.com
- **NMI Documentation**: https://docs.nmi.com/
- **Rock RMS Community**: https://community.rockrms.com/
- **Plugin Issues**: Create issue in GitHub repository
