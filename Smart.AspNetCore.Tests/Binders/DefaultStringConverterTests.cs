namespace Smart.AspNetCore.Binders;

public sealed class DefaultStringConverterTests
{
    [Flags]
    public enum AccessModes
    {
        None = 0,
        Read = 1,
        Write = 2
    }

    [Fact]
    public void ToInt32ReturnsZeroForInvalidInput()
    {
        Assert.Equal(0, DefaultStringConverter.ToInt32("abc"));
    }

    [Fact]
    public void ToGuidReturnsEmptyForInvalidInput()
    {
        Assert.Equal(Guid.Empty, DefaultStringConverter.ToGuid("not-a-guid"));
    }

    [Fact]
    public void ToDoubleParsesWithInvariantCulture()
    {
        Assert.Equal(1.5d, DefaultStringConverter.ToDouble("1.5"));
    }

    [Fact]
    public void TryToInt32ReturnsFalseForInvalidInput()
    {
        Assert.False(DefaultStringConverter.TryToInt32("abc", out var result));
        Assert.Equal(0, result);
    }

    [Fact]
    public void TryToInt32ReturnsTrueForValidInput()
    {
        Assert.True(DefaultStringConverter.TryToInt32("42", out var result));
        Assert.Equal(42, result);
    }

    [Fact]
    public void TryToGuidReturnsFalseForInvalidInput()
    {
        Assert.False(DefaultStringConverter.TryToGuid("not-a-guid", out _));
    }

    [Fact]
    public void TryToCharReturnsFalseForMultiCharInput()
    {
        Assert.False(DefaultStringConverter.TryToChar("ab", out _));
    }

    [Fact]
    public void TryToEnumReturnsFalseForInvalidName()
    {
        Assert.False(DefaultStringConverter.TryToEnum<DayOfWeek>("NotADay", out _));
    }

    [Fact]
    public void TryToEnumReturnsTrueForValidName()
    {
        Assert.True(DefaultStringConverter.TryToEnum<DayOfWeek>("Monday", out var result));
        Assert.Equal(DayOfWeek.Monday, result);
    }

    [Theory]
    [InlineData("99")]
    [InlineData("-1")]
    public void TryToEnumReturnsFalseForUndefinedNumber(string value)
    {
        Assert.False(DefaultStringConverter.TryToEnum<DayOfWeek>(value, out var result));
        Assert.Equal(DayOfWeek.Sunday, result);
    }

    [Fact]
    public void TryToEnumReturnsTrueForDefinedNumber()
    {
        Assert.True(DefaultStringConverter.TryToEnum<DayOfWeek>("1", out var result));
        Assert.Equal(DayOfWeek.Monday, result);
    }

    [Theory]
    [InlineData("Read,Write")]
    [InlineData("3")]
    public void TryToEnumReturnsTrueForFlagsCombination(string value)
    {
        Assert.True(DefaultStringConverter.TryToEnum<AccessModes>(value, out var result));
        Assert.Equal(AccessModes.Read | AccessModes.Write, result);
    }

    [Fact]
    public void TryToEnumReturnsFalseForUndefinedFlag()
    {
        Assert.False(DefaultStringConverter.TryToEnum<AccessModes>("7", out var result));
        Assert.Equal(AccessModes.None, result);
    }

    [Fact]
    public void ToEnumReturnsDefaultForUndefinedNumber()
    {
        Assert.Equal(DayOfWeek.Sunday, DefaultStringConverter.ToEnum<DayOfWeek>("99"));
    }

    [Fact]
    public void TryToDoubleParsesWithInvariantCulture()
    {
        Assert.True(DefaultStringConverter.TryToDouble("1.5", out var result));
        Assert.Equal(1.5d, result);
    }

    [Fact]
    public void TryToDateOnlyParsesIsoFormatWithInvariantCulture()
    {
        Assert.True(DefaultStringConverter.TryToDateOnly("2024-01-15", out var result));
        Assert.Equal(new DateOnly(2024, 1, 15), result);
    }
}
