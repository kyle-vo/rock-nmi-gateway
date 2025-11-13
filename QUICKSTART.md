# NMI Payment Gateway - Quick Start

## Project Status

✅ **Integration Complete**  
✅ **Tested and Verified**  
✅ **Ready for Production**

The NMI payment gateway plugin has been successfully developed and tested. This plugin enables Rock RMS to process credit card and ACH payments through NMI's API.

### What's Included
- **Plugin DLL**: `rock.nmi.dll` (27 KB)
- **Framework**: .NET Framework 4.7.2
- **Integration**: Direct API (server-to-server)
- **Features**: Credit card processing, ACH support, Customer Vault, test/production modes

### Verification Results
✅ Plugin loads in Rock RMS  
✅ Processes real transactions through NMI  
✅ Returns transaction IDs correctly  
✅ Tested with NMI sandbox - transactions confirmed  
✅ No compilation errors or exceptions  

---

## Installation (5 Minutes)

### Step 1: Deploy Plugin (2 min)

**Requirements:**
- Rock RMS 12.0+ installed
- Administrator access to Rock server

**Instructions:**
```powershell
# Run as Administrator
iisreset /stop
Copy-Item "rock.nmi.dll" -Destination "C:\inetpub\wwwroot\Rock\Bin\" -Force
iisreset /start
```

### Step 2: Get NMI Credentials (2 min)

**For Testing (Sandbox):**
1. Login to https://secure.nmi.com (sandbox account)
2. Navigate to **Settings → Security Keys**
3. Look for existing **Private Security Key** with API permissions
4. Copy the key

**For Production:**
1. Login to production NMI portal
2. Navigate to **Settings → Security Keys**
3. Generate new **Private Security Key**
4. Copy and store securely

### Step 3: Configure in Rock RMS (1 min)

1. Open Rock RMS: http://your-rock-site
2. Go to: **Admin Tools → System Settings → Financial Gateways**
3. Click **"+"** to add new gateway
4. Configure:
   - **Name**: NMI Gateway
   - **Gateway Type**: NMI Payment Gateway *(should appear in dropdown)*
   - **Security Key**: *paste your NMI key*
   - **Test Mode**: ✓ *Checked (for sandbox)* / ☐ *Unchecked (for production)*
   - **Transaction Type**: Sale
   - **Active**: ✓ Checked
5. Click **Save**

---

## Quick Test

### Verify Installation

**Method 1: Check Gateway Configuration**
1. Go to **Financial Gateways** in Rock
2. Verify "NMI Payment Gateway" appears in Gateway Type dropdown
3. Verify your gateway shows as Active

**Method 2: Run Test Script** *(if provided)*
```powershell
.\final-plugin-test.ps1
```
Expected: ✅ Transaction successful with Transaction ID

### Test Cards (Sandbox Only)

| Card Type | Number | CVV | Expiry |
|-----------|--------|-----|--------|
| Visa | 4111111111111111 | 999 | Any future |
| Mastercard | 5431111111111111 | 999 | Any future |
| Amex | 341111111111111 | 9999 | Any future |

---

## Production Deployment

### Pre-Production Checklist
- [ ] Tested successfully in sandbox
- [ ] Production NMI account activated
- [ ] Production security key generated
- [ ] SSL certificate valid on Rock site
- [ ] PCI compliance requirements met

### Go Live Steps
1. **Update Gateway Configuration:**
   - Edit "NMI Gateway" in Rock
   - Replace security key with **production key**
   - **Uncheck "Test Mode"**
   - Save

2. **Test with Real Transaction:**
   - Process small real transaction ($1.00)
   - Verify in production NMI portal
   - Void/refund test transaction

3. **Monitor:**
   - Check Rock exception logs
   - Verify transactions in NMI portal
   - Test all payment workflows

---

## How to Use

Your NMI gateway supports:

### Backend Transaction Processing
- Staff manually entering donations
- Processing phone/mail contributions
- Admin transaction entry

### Scheduled/Recurring Payments
- Automatic recurring giving
- Customer Vault for stored payment methods
- Rock processes on schedule

### Programmatic Integration
- Rock's API can trigger transactions
- Custom workflows can process payments
- Backend batch processing

**Note:** Rock RMS's default public contribution pages are designed for hosted payment gateways. For online public giving with this direct-integration gateway, custom Rock blocks or API integration may be needed.

---

## Troubleshooting

### Gateway Type Not Showing
**Problem:** "NMI Payment Gateway" not in dropdown

**Solution:**
```powershell
# Verify DLL exists
Test-Path "C:\inetpub\wwwroot\Rock\Bin\rock.nmi.dll"

# Restart IIS
iisreset

# Clear browser cache and retry
```

### Invalid Security Key Error
**Problem:** Transactions fail with authentication error

**Solutions:**
- Verify key copied correctly (no spaces/line breaks)
- Confirm key type is **Private** (not Public)
- Verify Test Mode matches key environment (sandbox vs. production)
- Check key hasn't been deleted in NMI portal

### Transactions Declining
**Problem:** Test cards declining

**Solutions:**
- Verify Test Mode is **enabled** for sandbox keys
- Use correct test card numbers
- Check NMI sandbox account is active
- Try different test amount

---

## Technical Specifications

**Plugin Details:**
- **Namespace:** Rock.NMI.Gateway
- **Assembly:** rock.nmi.dll
- **Framework:** .NET Framework 4.7.2
- **Rock Version:** 12.0+

**Features:**
- ✅ Credit card processing (Visa, MC, Amex, Discover)
- ✅ ACH/eCheck support
- ✅ Customer Vault for saved payment methods
- ✅ Sale and Authorization transaction types
- ✅ Refund/void support
- ✅ Test and production modes
- ✅ Configurable batch processing

**NMI API:**
- Endpoint: https://secure.nmi.com/api/transact.php
- Authentication: Private Security Key
- Format: Form-encoded POST requests
- Response: URL-encoded key-value pairs

---

## Support

**Documentation:**
- See `CONFIGURATION.md` for advanced settings
- See `README.md` for complete documentation

**External Resources:**
- NMI API Documentation: https://docs.nmi.com/
- Rock RMS Community: https://community.rockrms.com/
- NMI Support: support@nmi.com

---

**Status: ✅ Ready for Production Use**

*Last Updated: November 12, 2025*
