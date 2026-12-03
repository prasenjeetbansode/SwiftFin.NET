using System;
using ProwideCore.IO;
using ProwideCore.Model;
using ProwideCore.Model.Fields;
using ProwideCore.Model.MT;
using Xunit;

namespace ProwideCore.NET.Tests;

public class SwiftParserAndWriterTests
{
    private const string SampleMt103 = "{1:F01BANKBEBBAXXX2222123456}{2:I103BANKBEBBAXXXN}{3:{108:REF123}{121:eb6305c9-1f7f-49de-a61f-223456789abc}}{4:\r\n"
        + ":20:PAYMENT123456\r\n"
        + ":23B:CRED\r\n"
        + ":32A:261130USD50000,00\r\n"
        + ":50K:/123456789\r\nJOHN DOE\r\nNEW YORK\r\n"
        + ":59:/987654321\r\nJANE DOE\r\nLONDON\r\n"
        + ":71A:SHA\r\n"
        + ":72:/BNF/INVOICE 9988\r\n"
        + "-}{5:{CHK:123456789ABC}{PDE:}}";

    [Fact]
    public void Parse_SampleMt103_AllBlocksCorrect()
    {
        var msg = SwiftParser.Parse(SampleMt103);

        // Block 1
        Assert.NotNull(msg.Block1);
        Assert.Equal("F", msg.Block1!.ApplicationId);
        Assert.Equal("01", msg.Block1.ServiceId);
        Assert.Equal("BANKBEBBAXXX", msg.Block1.LogicalTerminal);
        Assert.Equal("2222", msg.Block1.SessionNumber);
        Assert.Equal("123456", msg.Block1.SequenceNumber);

        // Block 2
        Assert.NotNull(msg.Block2);
        Assert.True(msg.Block2!.IsInput);
        Assert.Equal("103", msg.Block2.MessageType);
        Assert.Equal("N", msg.Block2.MessagePriority);
        if (msg.Block2 is SwiftBlock2Input b2in)
        {
            Assert.Equal("BANKBEBBAXXX", b2in.ReceiverAddress);
        }

        // Block 3
        Assert.NotNull(msg.Block3);
        Assert.Equal("REF123", msg.Block3!.MUR);
        Assert.Equal("eb6305c9-1f7f-49de-a61f-223456789abc", msg.Block3.UETR);

        // Block 4
        Assert.NotNull(msg.Block4);
        Assert.Equal("PAYMENT123456", msg.Block4!.GetFieldValue("20"));
        Assert.Equal("CRED", msg.Block4.GetFieldValue("23B"));
        Assert.Equal("261130USD50000,00", msg.Block4.GetFieldValue("32A"));
        Assert.Equal("/123456789\r\nJOHN DOE\r\nNEW YORK", msg.Block4.GetFieldValue("50K"));
        Assert.Equal("/987654321\r\nJANE DOE\r\nLONDON", msg.Block4.GetFieldValue("59"));
        Assert.Equal("SHA", msg.Block4.GetFieldValue("71A"));

        // Block 5
        Assert.NotNull(msg.Block5);
        Assert.Equal("123456789ABC", msg.Block5!.Checksum);
        Assert.True(msg.Block5.PossibleDuplicateEmission);
    }

    [Fact]
    public void Roundtrip_Mt103_ProducesEquivalentFin()
    {
        var msg = SwiftParser.Parse(SampleMt103);
        string fin = SwiftWriter.WriteMessage(msg);

        var msg2 = SwiftParser.Parse(fin);

        Assert.Equal(msg.Block1!.Value, msg2.Block1!.Value);
        Assert.Equal(msg.Block2!.Value, msg2.Block2!.Value);
        Assert.Equal(msg.Block3!.MUR, msg2.Block3!.MUR);
        Assert.Equal(msg.Block3!.UETR, msg2.Block3!.UETR);
        Assert.Equal(msg.Block4!.GetFieldValue("20"), msg2.Block4!.GetFieldValue("20"));
        Assert.Equal(msg.Block4!.GetFieldValue("32A"), msg2.Block4!.GetFieldValue("32A"));
        Assert.Equal(msg.Block4!.GetFieldValue("50K"), msg2.Block4!.GetFieldValue("50K"));
        Assert.Equal(msg.Block4!.GetFieldValue("59"), msg2.Block4!.GetFieldValue("59"));
        Assert.Equal(msg.Block5!.Checksum, msg2.Block5!.Checksum);
    }

    [Fact]
    public void Parse_AckServiceMessage_CorrectlyIdentified()
    {
        // SWIFT ACK service message (serviceId 21, block 4 with {451:0})
        string ackFin = "{1:F21BANKBEBBAXXX2222123456}{4:{177:2611301200}{451:0}}";
        var msg = SwiftParser.Parse(ackFin);

        Assert.NotNull(msg.Block1);
        Assert.Equal("21", msg.Block1!.ServiceId);
        Assert.True(msg.IsAckNak);
        Assert.True(msg.IsAck);
        Assert.False(msg.IsNak);
        Assert.Equal("0", msg.Block4?.GetTagValue("451"));
    }

    [Fact]
    public void Parse_NakServiceMessage_CorrectlyIdentified()
    {
        // SWIFT NAK service message (serviceId 21, block 4 with {451:1} error code {405:T36})
        string nakFin = "{1:F21BANKBEBBAXXX2222123456}{4:{177:2611301200}{451:1}{405:T36}}";
        var msg = SwiftParser.Parse(nakFin);

        Assert.True(msg.IsAckNak);
        Assert.False(msg.IsAck);
        Assert.True(msg.IsNak);
        Assert.Equal("1", msg.Block4?.GetTagValue("451"));
        Assert.Equal("T36", msg.Block4?.GetTagValue("405"));
    }

    [Fact]
    public void Parse_OutputMessage_Block2OutputParsed()
    {
        string outFin = "{1:F01BANKBEBBAXXX2222123456}{2:O1031200950522BANKBEBBAXXX22221234569505221200N}{4:\r\n:20:REF1\r\n:32A:261130USD100,00\r\n-}";
        var msg = SwiftParser.Parse(outFin);

        Assert.NotNull(msg.Block2);
        Assert.True(msg.Block2!.IsOutput);
        Assert.False(msg.Block2.IsInput);
        Assert.Equal("103", msg.Block2.MessageType);

        var b2out = Assert.IsType<SwiftBlock2Output>(msg.Block2);
        Assert.Equal("1200", b2out.InputTime);
        Assert.Equal("950522BANKBEBBAXXX2222123456", b2out.MIR);
        Assert.Equal("950522", b2out.OutputDate);
        Assert.Equal("1200", b2out.OutputTime);
        Assert.Equal("N", b2out.MessagePriority);
    }
}
