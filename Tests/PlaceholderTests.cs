using Game;

namespace Tests;

public class PlaceholderTests
{
    [Fact]
    public void Placeholder_HasName()
    {
        Assert.Equal("OOAnD", Placeholder.Name);
    }
}
