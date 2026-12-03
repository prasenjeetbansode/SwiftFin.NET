using System;
using ProwideCore.Model;
using ProwideCore.Model.Fields;
using ProwideCore.Model.MT;
using Xunit;

namespace ProwideCore.NET.Tests;

public class TypedMTTests
{
    [Fact]
    public void MT103_ProgrammaticBuild_ValidFinGenerated()
    {
        var mt = new MT103();
        mt.SwiftMessage.Block1 = new SwiftBlock1("F", "01", "FOOBUS33AXXX", "1111", "222222");
        mt.SwiftMessage.Block2 = new SwiftBlock2Input("103", "BARCGB22XXXX", SwiftBlock2.PriorityNormal);
        mt.SwiftMessage.Block3 = new SwiftBlock3
        {
            UETR = "eb6305c9-1f7f-49de-a61f-223456789abc",
            MUR = "MURTEST123"
        };

        mt.Field20 = new Field20("REF20261130");
        mt.Field23B = new Field23B("CRED");
        mt.Field32A = new Field32A(new DateTime(2026, 11, 30), "EUR", 12500.50m);
        mt.Field50K = new Field50K("ACME CORP\r\nPARIS FRANCE", "FR761234567890");
        mt.Field59 = new Field59("GLOBAL LOGISTICS LTD\r\nBERLIN GERMANY", "DE89370400440532013000");
        mt.Field71A = new Field71A(Field71A.ChargesShared);

        string fin = mt.ToFin();
        Assert.Contains("{1:F01FOOBUS33AXXX1111222222}", fin);
        Assert.Contains("{2:I103BARCGB22XXXXN}", fin);
        Assert.Contains("{121:eb6305c9-1f7f-49de-a61f-223456789abc}", fin);
        Assert.Contains(":20:REF20261130", fin);
        Assert.Contains(":23B:CRED", fin);
        Assert.Contains(":32A:261130EUR12500,50", fin);
        Assert.Contains(":50K:/FR761234567890\r\nACME CORP\r\nPARIS FRANCE", fin);
        Assert.Contains(":59:/DE89370400440532013000\r\nGLOBAL LOGISTICS LTD\r\nBERLIN GERMANY", fin);
        Assert.Contains(":71A:SHA", fin);

        // Re-parse with MT103.Parse
        var parsed = MT103.Parse(fin);
        Assert.Equal("REF20261130", parsed.Reference);
        Assert.Equal("EUR", parsed.Currency);
        Assert.Equal(12500.50m, parsed.Amount);
        Assert.Equal(new DateTime(2026, 11, 30), parsed.ValueDate);
        Assert.Equal("FR761234567890", parsed.Field50K?.Account);
        Assert.Equal("DE89370400440532013000", parsed.Field59?.Account);
        Assert.Equal("SHA", parsed.Field71A?.Details);
    }

    [Fact]
    public void MT202_ParseAndRead_CorrectValues()
    {
        string fin = "{1:F01BANKBEBBAXXX2222123456}{2:I202BANKBEBBAXXXN}{4:\r\n"
            + ":20:TR202-001\r\n"
            + ":21:RELREF-001\r\n"
            + ":32A:261130USD1000000,00\r\n"
            + ":57A:DEUTDEDDFXX\r\n"
            + ":72:/ACC/SETTLEMENT\r\n"
            + "-}";

        var mt = MT202.Parse(fin);
        Assert.Equal("202", mt.MessageType);
        Assert.Equal("TR202-001", mt.Reference);
        Assert.Equal("RELREF-001", mt.RelatedReference);
        Assert.Equal("USD", mt.Currency);
        Assert.Equal(1000000.00m, mt.Amount);
        Assert.Equal("DEUTDEDDFXX", mt.Field57A?.BIC);
    }

    [Fact]
    public void MT940_StatementLinesAndBalances_Correct()
    {
        string fin = "{1:F01BANKBEBBAXXX2222123456}{2:I940BANKBEBBAXXXN}{4:\r\n"
            + ":20:STMT20261130\r\n"
            + ":25:123456789\r\n"
            + ":28C:150/1\r\n"
            + ":60F:C261130USD10000,00\r\n"
            + ":61:2611301130CR500,00NTRFNONREF//REF001\r\n"
            + ":61:2611301130DR200,00NTRFNONREF//REF002\r\n"
            + ":62F:C261130USD10300,00\r\n"
            + "-}";

        var mt = MT940.Parse(fin);
        Assert.Equal("940", mt.MessageType);
        Assert.Equal("STMT20261130", mt.Reference);
        Assert.Equal("123456789", mt.Account);
        Assert.Equal("150", mt.Field28C?.StatementNumber);
        Assert.Equal("1", mt.Field28C?.SequenceNumber);

        // Opening balance
        Assert.NotNull(mt.Field60F);
        Assert.True(mt.Field60F!.IsCredit);
        Assert.Equal("USD", mt.Field60F.Currency);
        Assert.Equal(10000.00m, mt.OpeningBalance);

        // Statement lines
        Assert.Equal(2, mt.StatementLines.Count);
        Assert.Equal(new DateTime(2026, 11, 30), mt.StatementLines[0].ValueDate);

        // Closing balance
        Assert.NotNull(mt.Field62F);
        Assert.True(mt.Field62F!.IsCredit);
        Assert.Equal("USD", mt.Field62F.Currency);
        Assert.Equal(10300.00m, mt.ClosingBalance);
    }

    [Fact]
    public void MTFactory_CreatesSpecificMTType()
    {
        string mt103Fin = "{1:F01BANKBEBBAXXX2222123456}{2:I103BANKBEBBAXXXN}{4:\r\n:20:REF1\r\n:32A:261130USD100,00\r\n-}";
        string mt202Fin = "{1:F01BANKBEBBAXXX2222123456}{2:I202BANKBEBBAXXXN}{4:\r\n:20:REF2\r\n:32A:261130USD200,00\r\n-}";
        string mt940Fin = "{1:F01BANKBEBBAXXX2222123456}{2:I940BANKBEBBAXXXN}{4:\r\n:20:REF3\r\n:60F:C261130USD10,00\r\n-}";

        var mt1 = MTFactory.Create(mt103Fin);
        var mt2 = MTFactory.Create(mt202Fin);
        var mt3 = MTFactory.Create(mt940Fin);

        Assert.IsType<MT103>(mt1);
        Assert.IsType<MT202>(mt2);
        Assert.IsType<MT940>(mt3);
    }

    [Fact]
    public void Json_Serialization_Works()
    {
        var mt = new MT103();
        mt.SwiftMessage.Block1 = new SwiftBlock1("F", "01", "TESTBIC1XXXX", "0000", "000000");
        mt.SwiftMessage.Block2 = new SwiftBlock2Input("103", "RECVBIC2XXXX", "N");
        mt.Field20 = new Field20("JSONTEST");
        mt.Field32A = new Field32A(new DateTime(2026, 11, 30), "USD", 500m);

        string json = mt.ToJson();
        Assert.Contains("JSONTEST", json);
        Assert.Contains("USD", json);

        var parsed = SwiftMessage.FromJson(json);
        Assert.NotNull(parsed);
        Assert.Equal("TESTBIC1XXXX", parsed!.Block1?.LogicalTerminal);
        Assert.Equal("103", parsed.MessageType);
    }
}
