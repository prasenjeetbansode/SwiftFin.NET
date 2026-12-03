# SwiftFin.NET

A high-performance, native C# .NET library for SWIFT FIN (ISO 15022) MT financial messaging, supporting both **.NET Framework** (`netstandard2.0`) and **.NET Core / .NET 8+** (`net8.0`).

Reverse-engineered and faithfully ported from the industry-standard [Prowide Core](https://github.com/prowide/prowide-core) Java framework.

---

## 🚀 Features

- **Full 5-Block Model**:
  - **Block 1**: Basic Header Block (`SwiftBlock1`) with application ID, service ID, logical terminal, session number, sequence number.
  - **Block 2**: Application Header Block (`SwiftBlock2Input`, `SwiftBlock2Output`) with message type, receiver address, MIR, priority, delivery monitoring.
  - **Block 3**: User Header Block (`SwiftBlock3`) with MUR (Tag 108), UETR (Tag 121), service identifiers.
  - **Block 4**: Text Block (`SwiftBlock4`) with field tags (:20:, :32A:, :50K:, :59:, etc.) and nested service blocks.
  - **Block 5**: Trailer Block (`SwiftBlock5`) with checksum (CHK), PDE, DLM.
  - **User Blocks**: User-defined blocks (`SwiftBlockUser`).
- **High-Speed Parser & Writer**:
  - `SwiftParser.Parse(string)`: Parses raw FIN messages with full support for multiline fields, service blocks, ACK/NAK messages.
  - `SwiftWriter.WriteMessage(msg)`: Serializes messages into standard SWIFT FIN format with correct CRLF formatting and block envelopes.
- **Typed MT Messages**:
  - `MT103`: Single Customer Credit Transfer.
  - `MT202`: General Financial Institution Transfer.
  - `MT940`: Customer Statement Message.
  - `MT950`: Statement Message.
  - `MTFactory.Create(fin)`: Dynamic factory returning the typed MT instance.
- **Batch Processing**:
  - `RJEReader` & `RJEWriter`: Streaming and batch processing of SWIFT RJE files (separated by `$`).
  - `PPCReader` & `PPCWriter`: Legacy DOS-PCC message file parsing.
- **Financial Validation & Utilities**:
  - `BIC`: Bank Identifier Code (ISO 9362) validation, component extraction, and formatting.
  - `IBAN`: International Bank Account Number (ISO 13616) validation using MOD 97-10 check digits, electronic and print formatting.
  - `SwiftFormatUtils`: SWIFT amounts (comma decimal separator) and date conversions (YYMMDD).
- **JSON Serialization**: Full built-in JSON export and import (`msg.ToJson()`, `SwiftMessage.FromJson()`).

---

## 📦 Installation

Install via NuGet Package Manager Console:
```powershell
Install-Package SwiftFin.NET
```

Or via .NET CLI:
```bash
dotnet add package SwiftFin.NET
```

---

## 💻 Quick Start

### 1. Parse an MT103 Payment Message
```csharp
using ProwideCore.Model.MT;

string fin = @"{1:F01BANKBEBBAXXX2222123456}{2:I103BANKBEBBAXXXN}{4:
:20:PAYMENT123456
:23B:CRED
:32A:261130USD50000,00
:50K:/123456789
JOHN DOE
NEW YORK
:59:/987654321
JANE DOE
LONDON
:71A:SHA
-}";

MT103 mt = MT103.Parse(fin);

Console.WriteLine($"Reference: {mt.Reference}");       // PAYMENT123456
Console.WriteLine($"Amount: {mt.Amount}");             // 50000.00
Console.WriteLine($"Currency: {mt.Currency}");         // USD
Console.WriteLine($"Value Date: {mt.ValueDate}");       // 2026-11-30
Console.WriteLine($"Ordering Customer: {mt.Field50K?.NameAndAddress}");
Console.WriteLine($"Beneficiary: {mt.Field59?.NameAndAddress}");
```

### 2. Build and Serialize an MT103 Message
```csharp
using System;
using ProwideCore.Model;
using ProwideCore.Model.Fields;
using ProwideCore.Model.MT;

var mt = new MT103();
mt.SwiftMessage.Block1 = new SwiftBlock1("F", "01", "FOOBUS33AXXX", "0000", "000000");
mt.SwiftMessage.Block2 = new SwiftBlock2Input("103", "BARCGB22XXXX", SwiftBlock2.PriorityNormal);
mt.SwiftMessage.Block3 = new SwiftBlock3
{
    UETR = "eb6305c9-1f7f-49de-a61f-223456789abc",
    MUR = "REF123456"
};

mt.Field20 = new Field20("TXREF20261130");
mt.Field23B = new Field23B("CRED");
mt.Field32A = new Field32A(new DateTime(2026, 11, 30), "EUR", 12500.50m);
mt.Field50K = new Field50K("ACME CORP\r\nPARIS FRANCE", "12345678");
mt.Field59 = new Field59("GLOBAL LOGISTICS LTD\r\nBERLIN GERMANY", "87654321");
mt.Field71A = new Field71A(Field71A.ChargesShared);

string finMessage = mt.ToFin();
Console.WriteLine(finMessage);
```

### 3. Read an RJE Batch File
```csharp
using ProwideCore.IO;
using ProwideCore.Model;

string rjeContent = "..."; // RJE file contents with '$' separators
using var reader = new RJEReader(rjeContent);

foreach (SwiftMessage msg in reader)
{
    Console.WriteLine($"Found message MT {msg.MessageType} from {msg.Sender}");
}
```

### 4. Validate BIC and IBAN
```csharp
using ProwideCore.Model;

// Validate BIC
bool isValidBic = BIC.IsValid("DEUTDEDDFXX"); // true

// Validate IBAN with MOD 97-10 check
bool isValidIban = IBAN.IsValid("DE89370400440532013000"); // true
var iban = new IBAN("DE89370400440532013000");
Console.WriteLine(iban.PrintFormat); // "DE89 3704 0044 0532 0130 00"
```

---

## License

Licensed under the Apache License, Version 2.0. See [LICENSE.txt](../../LICENSE.txt) for details.
