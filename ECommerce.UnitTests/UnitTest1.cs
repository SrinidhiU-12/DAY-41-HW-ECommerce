
namespace ECommerce.UnitTests;

public class UnitTest1
{
    [Fact]
    public void SampleTest_ShouldPass()
    {
        // Arrange
        int expected = 4;

        // Act
        int actual = 2 + 2;

        // Assert
        Assert.Equal(expected, actual);
    }
}
