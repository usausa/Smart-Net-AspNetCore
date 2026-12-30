namespace Smart.AspNetCore.Exceptions;

public sealed class HttpStatusExceptionExtensionsTests
{
    [Fact]
    public void NotFoundIfAcceptsValueType()
    {
        Assert.Equal(1, 1.NotFoundIf(static x => x == 0));
        Assert.Throws<NotFoundException>(() => 0.NotFoundIf(static x => x == 0));
    }
}
