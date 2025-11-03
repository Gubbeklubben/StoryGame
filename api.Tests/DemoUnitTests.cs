namespace api.Tests;

public class DemoUnitTests
{
    [Fact]
    public void TestFail()
    {
        Assert.Fail("Demo test!!!");
    }


    [Fact]
    public void TestSuccess()
    {
        Assert.True(true);
    }
}