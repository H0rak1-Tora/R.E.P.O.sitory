using Xunit;
using LogHound.Core;
namespace LogHound.Tests;


public class LogParserTests
{
    [Theory]
    [InlineData("127.0.0.1 - - [10/Oct/2000:13:55:36 -0700] \"GET /index.html HTTP/1.0\" 200 2326")]
    [InlineData("192.168.1.1 - - [15/May/2020:10:30:00 +0300] \"POST /login HTTP/1.1\" 404 512")]
    public void Parse_ValidLine_ReturnsLogEntry(string line)
    {
        LogEntry? result = LogParser.Parse(line);
        Assert.NotNull(result);
    }

    [Fact]
    public void Parse_EmptyLine_ReturnsNull()
    {
        LogEntry? result = LogParser.Parse("");
        Assert.Null(result);
    }

    [Theory]
    [InlineData("Hello world")]
    [InlineData("This is just some random text")]
    public void Parse_RandomText_ReturnsNull(string line)
    {
        LogEntry? result = LogParser.Parse(line);
        Assert.Null(result);
    }

    [Theory]
    [InlineData("127.0.0.1 - - [10/Oct/2000:13:55:36")]
    [InlineData("192.168.1.1 - - [15/May/2020:10:30:00 +0300] \"POST /login")]
    public void Parse_TruncatedLine_ReturnsNull(string line)
    {
        LogEntry? result = LogParser.Parse(line);
        Assert.Null(result);
    }
}
