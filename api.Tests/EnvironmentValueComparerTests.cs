using api.DAL;

namespace api.Tests;

public class EnvironmentValueComparerTests
{
    [Fact]
    public void TestEmptyEqual()
    {
        var d1 = new Dictionary<string, bool>();
        var d2 = new Dictionary<string, bool>();
        var comparer = new EnvironmentValueComparer();
        Assert.True(comparer.Equals(d1, d2));
    }
    
    [Fact]
    public void TestNonEmptyEqual()
    {
        var d1 = new Dictionary<string, bool>()
        {
            { "var1", true },
            { "var2", true },
        };
        var d2 = new Dictionary<string, bool>(d1);
        var comparer = new EnvironmentValueComparer();
        
        Assert.True(comparer.Equals(d1, d2));
    }
    
    [Fact]
    public void TestUpdateValueNotEqual()
    {
        var d1 = new Dictionary<string, bool>()
        {
            { "var1", true },
            { "var2", true },
        };
        var d2 = new Dictionary<string, bool>(d1)
        {
            ["var2"] = false
        };
        var comparer = new EnvironmentValueComparer();
        
        Assert.False(comparer.Equals(d1, d2));
    }


    [Fact]
    public void TestAddValueNotEqual()
    {
        var d1 = new Dictionary<string, bool>()
        {
            { "var1", true },
            { "var2", true },
        };
        var d2 = new Dictionary<string, bool>(d1)
        {
            { "var3", false }
        };
        var comparer = new EnvironmentValueComparer();
        
        Assert.False(comparer.Equals(d1, d2));
    }


    [Fact]
    public void TestRemoveValueNotEqual()
    {
        var d1 = new Dictionary<string, bool>()
        {
            { "var1", true },
            { "var2", true },
        };
        var d2 = new Dictionary<string, bool>(d1);
        d2.Remove("var1");
        var comparer = new EnvironmentValueComparer();
        
        Assert.False(comparer.Equals(d1, d2));
    }
}