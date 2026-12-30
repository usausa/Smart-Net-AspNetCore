namespace Smart.AspNetCore.Binders;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

//--------------------------------------------------------------------------------
// Model / Binder
//--------------------------------------------------------------------------------

internal static partial class NullableBinder
{
    [Bind]
    public static partial NullableRequest BindLenient(IQueryCollection query);

    [Bind(Strict = true)]
    public static partial NullableRequest BindStrict(IQueryCollection query);

    [Bind]
    public static partial void BindTo(IQueryCollection query, NullableRequest target);

    [Bind]
    public static partial NullableRequest BindDictionary(Dictionary<string, string> values);
}

internal sealed class NullableRequest
{
    public int? Age { get; set; }

    public SampleColor? Color { get; set; }

    public DateTime? Date { get; set; }

    public char? Mark { get; set; }

    public int?[] Values { get; set; } = [];

    [BindConverter(typeof(MinusOneConverter))]
    public int? Custom { get; set; }
}

internal static class MinusOneConverter
{
    public static int ToInt32(ReadOnlySpan<char> value) =>
        DefaultStringConverter.TryToInt32(value, out var result) ? result : -1;
}

//--------------------------------------------------------------------------------
// Test
//--------------------------------------------------------------------------------

public sealed class NullableBinderTests
{
    private static readonly string[] ArrayInput = ["1", string.Empty, "abc"];

    private static readonly string[] ArrayInputWithEmpty = ["1", string.Empty];

    private static readonly int?[] ExpectedValues = [1, null, null];

    private static readonly int?[] ExpectedValuesWithEmpty = [1, null];

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    public void UnreadableValueBindsAsNull(string value)
    {
        var query = CreateQuery(("Age", value), ("Color", value), ("Date", value));

        var result = NullableBinder.BindLenient(query);

        Assert.Null(result.Age);
        Assert.Null(result.Color);
        Assert.Null(result.Date);
    }

    [Fact]
    public void ReadableValueBinds()
    {
        var query = CreateQuery(("Age", "0"), ("Color", "Green"), ("Date", "2026-01-02"));

        var result = NullableBinder.BindLenient(query);

        Assert.Equal(0, result.Age);
        Assert.Equal(SampleColor.Green, result.Color);
        Assert.Equal(new DateTime(2026, 1, 2), result.Date);
    }

    [Fact]
    public void UnreadableArrayElementBindsAsNull()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues> { ["Values"] = [with(ArrayInput)] });

        var result = NullableBinder.BindLenient(query);

        Assert.Equal(ExpectedValues, result.Values);
    }

    [Fact]
    public void EmptyValueClearsExistingValue()
    {
        var target = new NullableRequest { Age = 5, Color = SampleColor.Blue };

        NullableBinder.BindTo(CreateQuery(("Age", string.Empty)), target);

        Assert.Null(target.Age);
        Assert.Equal(SampleColor.Blue, target.Color);
    }

    [Fact]
    public void UnreadableDictionaryValueBindsAsNull()
    {
        var result = NullableBinder.BindDictionary(new Dictionary<string, string> { ["Age"] = "abc" });

        Assert.Null(result.Age);
    }

    [Fact]
    public void CustomConverterResultIsAssigned()
    {
        var result = NullableBinder.BindLenient(CreateQuery(("Custom", "abc")));

        Assert.Equal(-1, result.Custom);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void EmptyValueBindsAsNullInStrict(string value)
    {
        var query = CreateQuery(("Age", value), ("Color", value), ("Date", value));

        var result = NullableBinder.BindStrict(query);

        Assert.Null(result.Age);
        Assert.Null(result.Color);
        Assert.Null(result.Date);
    }

    [Fact]
    public void WhiteSpaceCharBindsInStrict()
    {
        var result = NullableBinder.BindStrict(CreateQuery(("Mark", " ")));

        Assert.Equal(' ', result.Mark);
    }

    [Fact]
    public void EmptyArrayElementBindsAsNullInStrict()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues> { ["Values"] = [with(ArrayInputWithEmpty)] });

        var result = NullableBinder.BindStrict(query);

        Assert.Equal(ExpectedValuesWithEmpty, result.Values);
    }

    [Fact]
    public void InvalidValueThrowsFormatExceptionInStrict()
    {
        Assert.Throws<FormatException>(() => NullableBinder.BindStrict(CreateQuery(("Age", "abc"))));
    }

    private static QueryCollection CreateQuery(params (string Key, string Value)[] values) =>
        new(values.ToDictionary(static x => x.Key, static x => new StringValues(x.Value)));
}
