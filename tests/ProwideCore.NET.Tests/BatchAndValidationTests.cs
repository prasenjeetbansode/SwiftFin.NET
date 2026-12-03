using System;
using System.Collections.Generic;
using System.IO;
using ProwideCore.IO;
using ProwideCore.Model;
using ProwideCore.Model.Fields;
using ProwideCore.Model.MT;
using ProwideCore.Utils;
using Xunit;

namespace ProwideCore.NET.Tests;

public class BatchAndValidationTests
{
    [Fact]
    public void RJEReader_MultipleMessages_ParsedCorrectly()
    {
        string msg1 = "{1:F01BANKBEBBAXXX2222123456}{2:I103BANKBEBBAXXXN}{4:\r\n:20:MSG1\r\n:32A:261130USD100,00\r\n-}";
        string msg2 = "{1:F01BANKBEBBAXXX2222123457}{2:I103BANKBEBBAXXXN}{4:\r\n:20:MSG2\r\n:32A:261130USD200,00\r\n-}";
        string msg3 = "{1:F01BANKBEBBAXXX2222123458}{2:I202BANKBEBBAXXXN}{4:\r\n:20:MSG3\r\n:32A:261130EUR300,00\r\n-}";

        string rjeBatch = $"{msg1}\r\n$\r\n{msg2}\r\n$\r\n{msg3}";

        using var reader = new RJEReader(rjeBatch);
        var messages = reader.ReadAll();

        Assert.Equal(3, messages.Count);
        Assert.Equal("MSG1", messages[0].Block4?.GetFieldValue("20"));
        Assert.Equal("MSG2", messages[1].Block4?.GetFieldValue("20"));
        Assert.Equal("MSG3", messages[2].Block4?.GetFieldValue("20"));
    }

    [Fact]
    public void RJEWriter_WriteAll_RoundtripsSuccessfully()
    {
        var list = new List<SwiftMessage>
        {
            new MT103 { Field20 = new Field20("TX1"), Field32A = new Field32A(new DateTime(2026, 11, 30), "USD", 100m) }.SwiftMessage,
            new MT103 { Field20 = new Field20("TX2"), Field32A = new Field32A(new DateTime(2026, 11, 30), "EUR", 200m) }.SwiftMessage
        };

        string rjeOutput = RJEWriter.WriteAll(list);
        Assert.Contains("$", rjeOutput);

        using var reader = new RJEReader(rjeOutput);
        var reRead = reader.ReadAll();

        Assert.Equal(2, reRead.Count);
        Assert.Equal("TX1", reRead[0].Block4?.GetFieldValue("20"));
        Assert.Equal("TX2", reRead[1].Block4?.GetFieldValue("20"));
    }

    [Fact]
    public void PPC_WriteAndRead_RoundtripsSuccessfully()
    {
        var msg = new MT103 { Field20 = new Field20("PPC-TEST") }.SwiftMessage;
        string ppcString = PPCWriter.WriteAll(new[] { msg });

        using var reader = new PPCReader(ppcString);
        var reRead = reader.ReadAll();

        Assert.Single(reRead);
        Assert.Equal("PPC-TEST", reRead[0].Block4?.GetFieldValue("20"));
    }

    [Fact]
    public void BIC_ValidationAndComponents()
    {
        // Valid 8-char BIC
        Assert.True(BIC.IsValid("DEUTDEDD"));
        var bic8 = new BIC("DEUTDEDD");
        Assert.Equal("DEUT", bic8.Institution);
        Assert.Equal("DE", bic8.Country);
        Assert.Equal("DD", bic8.Location);
        Assert.Equal("XXX", bic8.Branch);
        Assert.Equal("DEUTDEDDXXX", bic8.FullCode);

        // Valid 11-char BIC
        Assert.True(BIC.IsValid("DEUTDEDDFXX"));
        var bic11 = new BIC("DEUTDEDDFXX");
        Assert.Equal("FXX", bic11.Branch);

        // Invalid BICs
        Assert.False(BIC.IsValid("INVALID"));
        Assert.False(BIC.IsValid(""));
        Assert.False(BIC.IsValid("12345678"));
        Assert.False(BIC.IsValid(null));
    }

    [Fact]
    public void IBAN_ValidationAndFormatting()
    {
        // Known valid German IBAN
        string validIban = "DE89370400440532013000";
        Assert.True(IBAN.IsValid(validIban));

        var iban = new IBAN(validIban);
        Assert.Equal("DE", iban.CountryCode);
        Assert.Equal("89", iban.CheckDigits);
        Assert.Equal("370400440532013000", iban.BBAN);
        Assert.Equal("DE89 3704 0044 0532 0130 00", iban.PrintFormat);

        // Invalid IBAN (corrupted check digit)
        string corruptedIban = "DE88370400440532013000";
        Assert.False(IBAN.IsValid(corruptedIban));
        Assert.Throws<ArgumentException>(() => new IBAN(corruptedIban));
    }

    [Fact]
    public void SwiftFormatUtils_AmountsAndDates()
    {
        // Amounts
        Assert.Equal(1000.50m, SwiftFormatUtils.ParseAmount("1000,50"));
        Assert.Equal(50000.00m, SwiftFormatUtils.ParseAmount("50000,00"));
        Assert.Equal(1234.56m, SwiftFormatUtils.ParseAmount("1234.56"));
        Assert.Equal("1000,50", SwiftFormatUtils.FormatAmount(1000.50m));

        // Dates
        var date = new DateTime(2026, 11, 30);
        Assert.Equal("261130", SwiftFormatUtils.FormatDate(date));
        Assert.Equal(new DateTime(2026, 11, 30), SwiftFormatUtils.ParseDate("261130"));
    }

    [Fact]
    public void RJEReader_ParseActualProwideCoreTestFile_Succeeds()
    {
        string path = @"E:\AGy projects\swift\prowide-core\src\test\resources\MT103-bulk-with-ack.rje";
        if (File.Exists(path))
        {
            string content = File.ReadAllText(path);
            using var reader = new RJEReader(content);
            var messages = reader.ReadAll();

            Assert.Equal(3, messages.Count);

            Assert.Contains(messages, m => m.Block4?.GetTagByName("20")?.Value == "234234233");
            Assert.Contains(messages, m => m.Block4?.GetTagByName("20")?.Value == "C4772342333");
            Assert.Contains(messages, m => m.Block4?.GetTagByName("20")?.Value == "201904250034434");

            var firstMsg = messages[0];
            var mt103 = new MT103(firstMsg);
            Assert.Equal("234234233", mt103.Reference);
            Assert.Equal("USD", mt103.Currency);
            Assert.Equal(3700m, mt103.Amount);
        }
    }
}
