
using Xunit;
using LogHound.Core;

namespace LogHound.Tests;

public class LogParserTests
{
    [Fact]
    public void Parse_ValidLine_ReturnsLogEntry()
    {
        string line = "127.0.0.1 - - [10/Oct/2000:13:55:36 -0700] \"GET /apache_pb.gif HTTP/1.0\" 200 2326";

        LogEntry? result = LogParser.Parse(line);
        LogEntry entry = Assert.IsType<LogEntry>(result);
        Assert.Equal("127.0.0.1", entry.Ip);
        Assert.Equal("GET", entry.Method);
        Assert.Equal("/apache_pb.gif", entry.Path);
        Assert.Equal(200, entry.Status);
    }
    [Fact]
    public void Parse_EmptyLine_ReturnsNull() { 
    
        LogEntry? result = LogParser.Parse("");

        Assert.Null(result);
    }
    [Fact]
    public void Parse_InvalidIp_ReturnsNull() { 
    
        string line = "999.999.999.999 - - [10/Oct/2000:13:55:36 -0700] \"GET /apache_pb.gif HTTP/1.0\" 200 2326";

        LogEntry? result = LogParser.Parse(line);

        Assert.Null(result);
    }
    public void Parse_InvalidDate_ReturnsNull() { 
        string line = "127.0.0.1 - - [32/Oct/2000:13:55:36 -0700] \"GET /apache_pb.gif HTTP/1.0\" 200 2326";
        LogEntry? result = LogParser.Parse(line);
        Assert.Null(result);
    }
}
