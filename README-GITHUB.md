# NMI Payment Gateway for Rock RMS

A production-ready payment gateway plugin that integrates NMI payment processing with Rock RMS.

## Status

✅ **Complete and Tested**  
✅ **Production Ready**  
✅ **Verified with NMI Sandbox**

## Features

- ✅ Credit card processing (Visa, MC, Amex, Discover)
- ✅ ACH/eCheck support
- ✅ Customer Vault for saved payment methods
- ✅ Sale and Authorization transaction types
- ✅ Refund/void support
- ✅ Test and production modes
- ✅ Configurable batch processing

## Quick Start

### Installation

1. **Download** the latest `rock.nmi.dll` from releases
2. **Deploy** to Rock RMS:
   ```powershell
   # Run as Administrator
   iisreset /stop
   Copy-Item "rock.nmi.dll" -Destination "C:\inetpub\wwwroot\Rock\Bin\" -Force
   iisreset /start
   ```
3. **Configure** in Rock: Admin Tools → Financial Gateways → Add Gateway
4. **See** `QUICKSTART.md` for detailed steps

### Requirements

- Rock RMS 12.0+
- .NET Framework 4.7.2
- NMI merchant account (test or production)

## Documentation

- **[QUICKSTART.md](QUICKSTART.md)** - Installation and setup guide
- **[CONFIGURATION.md](CONFIGURATION.md)** - Advanced configuration
- **[README.md](README.md)** - Complete documentation

## Building from Source

### Prerequisites

- Visual Studio 2022 or later
- .NET Framework 4.7.2 SDK
- Rock RMS DLLs (Rock.dll, Rock.Rest.dll)

### Build Steps

1. Clone the repository
2. Copy Rock DLLs to `lib/` folder:
   ```powershell
   Copy-Item "C:\inetpub\wwwroot\Rock\Bin\Rock.dll" "lib\"
   Copy-Item "C:\inetpub\wwwroot\Rock\Bin\Rock.Rest.dll" "lib\"
   ```
3. Open `rock.nmi.sln` in Visual Studio
4. Build → Rebuild Solution
5. Output: `rock.nmi\bin\Debug\rock.nmi.dll`

## Testing

Run the included test script:
```powershell
.\final-plugin-test.ps1
```

Expected output: Transaction processed successfully with Transaction ID from NMI.

## Technical Details

- **Namespace**: Rock.NMI.Gateway
- **Assembly**: rock.nmi.dll
- **Framework**: .NET Framework 4.7.2
- **NMI API**: https://secure.nmi.com/api/transact.php

## Project Structure

```
rock.nmi/
├── Gateway/
│   └── NMI.cs              # Main gateway component
├── Models/
│   ├── NMIRequest.cs       # API request model
│   └── NMIResponse.cs      # API response parser
├── Services/
│   └── NMIApiClient.cs     # HTTP client for NMI API
└── rock.nmi.csproj         # Project file
```

## Usage

This gateway supports:
- Backend transaction processing by staff
- Scheduled/recurring payments
- Programmatic API-based transactions
- Admin-entered donations

**Note:** Rock RMS's default public contribution pages require hosted payment gateways. For online public giving, custom Rock blocks or API integration may be needed.

## Support

- **NMI Documentation**: https://docs.nmi.com/
- **Rock RMS Community**: https://community.rockrms.com/
- **Issues**: Use GitHub Issues for bug reports

## License

[Specify your license here]

## Contributing

Contributions welcome! Please open an issue or pull request.

## Changelog

See releases for version history.

---

**Version**: 1.0.0  
**Last Updated**: November 12, 2025  
**Status**: Production Ready
