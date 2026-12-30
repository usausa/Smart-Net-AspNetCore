namespace Smart.AspNetCore.Generator;

using System.Globalization;

public class DiagnosticTests
{
    private const string Head =
        """
        using Microsoft.AspNetCore.Http;
        using Smart.AspNetCore.Binders;

        """;

    // ------------------------------------------------------------
    // Method definition
    // ------------------------------------------------------------

    [Fact]
    public void San0001NonStaticMethodEmitsDiagnostic()
    {
        // Arrange
        const string source = Head + """
            internal sealed class Target { public int Id { get; set; } }

            internal partial class Binder
            {
                [Bind]
                public partial Target BindSample(IQueryCollection query);
            }
            """;

        // Act
        var result = CompilationHelper.RunGenerator(source);

        // Assert
        Assert.Contains(result.Diagnostics, static x => x.Id == "SAN0001");
    }

    [Fact]
    public void San0002NonPartialContainingTypeEmitsDiagnostic()
    {
        const string source = Head + """
            internal sealed class Target { public int Id { get; set; } }

            internal static class Binder
            {
                [Bind]
                public static partial Target Bind(IQueryCollection query);
            }
            """;

        AssertReported("SAN0002", source);
    }

    [Fact]
    public void San0003GenericMethodEmitsDiagnostic()
    {
        const string source = Head + """
            internal sealed class Target { public int Id { get; set; } }

            internal static partial class Binder
            {
                [Bind]
                public static partial Target Bind<TX>(IQueryCollection query);
            }
            """;

        AssertReported("SAN0003", source);
    }

    [Fact]
    public void San0004NoParameterEmitsDiagnostic()
    {
        // Arrange
        const string source = Head + """
            internal sealed class Target { public int Id { get; set; } }

            internal static partial class Binder
            {
                [Bind]
                public static partial Target BindSample();
            }
            """;

        // Act
        var result = CompilationHelper.RunGenerator(source);

        // Assert
        Assert.Contains(result.Diagnostics, static x => x.Id == "SAN0004");
    }

    [Fact]
    public void San0004UnsupportedParameterTypeEmitsDiagnostic()
    {
        // Arrange
        const string source = Head + """
            internal sealed class Target { public int Id { get; set; } }

            internal static partial class Binder
            {
                [Bind]
                public static partial Target BindSample(int query);
            }
            """;

        // Act
        var result = CompilationHelper.RunGenerator(source);

        // Assert
        Assert.Contains(result.Diagnostics, static x => x.Id == "SAN0004");
    }

    [Fact]
    public void San0005NestedContainingTypeEmitsDiagnostic()
    {
        const string source = Head + """
            internal sealed class Target { public int Id { get; set; } }

            internal static class Outer
            {
                internal static partial class Binder
                {
                    [Bind]
                    public static partial Target Bind(IQueryCollection query);
                }
            }
            """;

        AssertReported("SAN0005", source);
    }

    [Fact]
    public void San0005FileLocalContainingTypeEmitsDiagnostic()
    {
        const string source = Head + """
            internal sealed class Target { public int Id { get; set; } }

            file static partial class Binder
            {
                [Bind]
                public static partial Target Bind(IQueryCollection query);
            }
            """;

        Assert.Equal(["CS8795", "SAN0005"], CompilationHelper.GetProblemIds(source).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void San0008AbstractTargetEmitsDiagnostic()
    {
        const string source = Head + """
            internal abstract class Target { public int Id { get; set; } }

            internal static partial class Binder
            {
                [Bind]
                public static partial Target Bind(IQueryCollection query);
            }
            """;

        AssertReported("SAN0008", source);
    }

    [Fact]
    public void San0009TargetWithoutParameterlessConstructorEmitsDiagnostic()
    {
        const string source = Head + """
            internal sealed class Target
            {
                public Target(int x) { Id = x; }

                public int Id { get; set; }
            }

            internal static partial class Binder
            {
                [Bind]
                public static partial Target Bind(IQueryCollection query);
            }
            """;

        AssertReported("SAN0009", source);
    }

    [Theory]
    [InlineData("private protected Target() { }")]
    [InlineData("[System.Obsolete(\"Use another\", true)] public Target() { }")]
    public void San0009UncallableConstructorEmitsDiagnostic(string constructor)
    {
        var source = Head + $$"""
            internal class Target
            {
                {{constructor}}

                public int Id { get; set; }
            }

            internal static partial class Binder
            {
                [Bind]
                public static partial Target Bind(IQueryCollection query);
            }
            """;

        Assert.Equal(["SAN0009"], CompilationHelper.GetProblemIds(source));
    }

    [Fact]
    public void San0009NullableStructTargetEmitsDiagnostic()
    {
        const string source = Head + """
            internal struct Target { public int Id { get; set; } }

            internal static partial class Binder
            {
                [Bind]
                public static partial Target? Bind(IQueryCollection query);
            }
            """;

        Assert.Equal(["SAN0009"], CompilationHelper.GetProblemIds(source));
    }

    // ------------------------------------------------------------
    // Target
    // ------------------------------------------------------------

    [Theory]
    [InlineData("void Bind(IQueryCollection query, StructTarget target)")]
    [InlineData("void Bind(IQueryCollection query, in StructTarget target)")]
    [InlineData("void Bind(IQueryCollection query, ref readonly StructTarget target)")]
    [InlineData("void Bind(IQueryCollection query, out StructTarget target)")]
    [InlineData("void Bind(IQueryCollection query, out ClassTarget target)")]
    [InlineData("void Bind(IQueryCollection query, ref StructTarget? target)")]
    [InlineData("void Bind(IQueryCollection query, TX target)")]
    [InlineData("StructTarget Bind(IQueryCollection query, in StructTarget target)")]
    [InlineData("StructTarget? Bind(IQueryCollection query, StructTarget? target)")]
    public void San0006UnbindableTargetEmitsDiagnostic(string method)
    {
        Assert.Equal(["SAN0006"], CompilationHelper.GetProblemIds(TargetSource(method)));
    }

    [Theory]
    [InlineData("void Bind(IQueryCollection query, ref StructTarget target)")]
    [InlineData("void Bind(IQueryCollection query, ref ClassTarget target)")]
    [InlineData("void Bind(IQueryCollection query, in ClassTarget target)")]
    [InlineData("void Bind(IQueryCollection query, ITarget target)")]
    [InlineData("StructTarget Bind(IQueryCollection query, StructTarget target)")]
    [InlineData("StructTarget Bind(IQueryCollection query, ref StructTarget target)")]
    [InlineData("ITarget Bind(IQueryCollection query, ClassTarget target)")]
    [InlineData("object Bind(IQueryCollection query, StructTarget target)")]
    public void BindableTargetIsSupported(string method)
    {
        Assert.Empty(CompilationHelper.GetProblemIds(TargetSource(method)));
    }

    [Theory]
    [InlineData("int Bind(IQueryCollection query, ClassTarget target)")]
    [InlineData("ClassTarget Bind(IQueryCollection query, ITarget target)")]
    [InlineData("System.Threading.Tasks.Task<ClassTarget> Bind(IQueryCollection query, ClassTarget target)")]
    public void San0007ReturnTypeMismatchEmitsDiagnostic(string method)
    {
        Assert.Equal(["SAN0007"], CompilationHelper.GetProblemIds(TargetSource(method)));
    }

    // ------------------------------------------------------------
    // Converter
    // ------------------------------------------------------------

    [Theory]
    [InlineData("Outer.PrivateConverter")]
    [InlineData("FileConverter")]
    [InlineData("OpenConverter<>")]
    public void San0010ConverterNotReferableEmitsDiagnostic(string converter)
    {
        var source = Head + $$"""
            file static class FileConverter
            {
                public static int ToValue(System.ReadOnlySpan<char> value) => 1;
            }

            internal static class OpenConverter<TX>
            {
                public static int ToValue(System.ReadOnlySpan<char> value) => 1;
            }

            internal sealed class Outer
            {
                private static class PrivateConverter
                {
                    public static int ToValue(System.ReadOnlySpan<char> value) => 1;
                }

                internal sealed class Target
                {
                    [BindConverter(typeof({{converter}}))]
                    public int Id { get; set; }
                }
            }

            internal static partial class Binder
            {
                [Bind]
                public static partial Outer.Target Bind(IQueryCollection query);
            }
            """;

        Assert.Equal(["SAN0010"], CompilationHelper.GetProblemIds(source));
    }

    [Theory]
    [InlineData("public static Value Second(System.ReadOnlySpan<char> value) => new();")]
    [InlineData("public static Value? Second(System.ReadOnlySpan<char> value) => null;")]
    public void San0012AmbiguousConverterMethodUsesTheFirst(string method)
    {
        var source = ConverterSource("public static Value First(System.ReadOnlySpan<char> value) => new(); " + method);

        Assert.Equal(["SAN0012"], CompilationHelper.GetProblemIds(source));
        Assert.Contains("global::Converter.First(", CompilationHelper.RunGenerator(source).GeneratedCode, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("private static Value Other(System.ReadOnlySpan<char> value) => new();")]
    [InlineData("[System.Obsolete(\"Use another\", true)] public static Value Other(System.ReadOnlySpan<char> value) => new();")]
    [InlineData("public static Value Other<TX>(System.ReadOnlySpan<char> value) => new();")]
    [InlineData("public static Value Other(ref System.ReadOnlySpan<char> value) => new();")]
    public void UncallableConverterMethodIsNotSelected(string method)
    {
        var source = ConverterSource(method + " public static Value ToValue(System.ReadOnlySpan<char> value) => new();");

        Assert.Empty(CompilationHelper.GetProblemIds(source));
        Assert.Contains("global::Converter.ToValue(", CompilationHelper.RunGenerator(source).GeneratedCode, StringComparison.Ordinal);
    }

    [Fact]
    public void ConversionOperatorIsNotSelected()
    {
        const string source = Head + """
            internal sealed class Value
            {
                public static explicit operator Value(System.ReadOnlySpan<char> value) => new();

                public static Value ToValue(System.ReadOnlySpan<char> value) => new();
            }

            internal sealed class Target
            {
                [BindConverter(typeof(Value))]
                public Value Item { get; set; } = new();
            }

            internal static partial class Binder
            {
                [Bind]
                public static partial Target Bind(IQueryCollection query);
            }
            """;

        Assert.Empty(CompilationHelper.GetProblemIds(source));
        Assert.Contains("global::Value.ToValue(", CompilationHelper.RunGenerator(source).GeneratedCode, StringComparison.Ordinal);
    }

    [Fact]
    public void PrivateConverterNestedInBindClassIsSupported()
    {
        const string source = Head + """
            internal sealed class Target { public int Id { get; set; } }

            internal static partial class Binder
            {
                [Bind]
                [BindConverter(typeof(Converter))]
                public static partial Target Bind(IQueryCollection query);

                private static class Converter
                {
                    public static int ToValue(System.ReadOnlySpan<char> value) => 1;
                }
            }
            """;

        Assert.Empty(CompilationHelper.GetProblemIds(source));
        Assert.Contains("global::Binder.Converter.ToValue(", CompilationHelper.RunGenerator(source).GeneratedCode, StringComparison.Ordinal);
    }

    // ------------------------------------------------------------
    // Property binding
    // ------------------------------------------------------------

    [Fact]
    public void San0011UnconvertiblePropertyEmitsDiagnostic()
    {
        var result = CompilationHelper.RunGenerator(Head + """
            internal sealed class SampleTarget
            {
                public int Id { get; set; }

                public System.Text.StringBuilder Builder { get; set; } = new();
            }

            internal static partial class SampleBinder
            {
                [Bind]
                public static partial SampleTarget BindSample(IQueryCollection query);
            }
            """);

        var reported = Assert.Single(result.Diagnostics, static x => x.Id == "SAN0011");
        Assert.Contains("Builder", reported.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }

    [Fact]
    public void San0011ConvertiblePropertiesReportEmitsNoDiagnostic()
    {
        var result = CompilationHelper.RunGenerator(Head + """
            internal sealed class ConvertibleTarget
            {
                public int Id { get; set; }

                public string? Name { get; set; }
            }

            internal static partial class ConvertibleBinder
            {
                [Bind]
                public static partial ConvertibleTarget BindConvertible(IQueryCollection query);
            }
            """);

        CompilationHelper.AssertNoGeneratorErrors(result);
        Assert.DoesNotContain(result.Diagnostics, static x => x.Id == "SAN0011");
        Assert.Contains("ToInt32", result.GeneratedCode, StringComparison.Ordinal);
    }

    // ------------------------------------------------------------
    // Valid
    // ------------------------------------------------------------

    [Fact]
    public void GenericContainingTypeIsSupported()
    {
        var result = CompilationHelper.RunGenerator(Head + """
            internal sealed class Target { public int Id { get; set; } }

            internal static partial class Binder<TX>
            {
                [Bind]
                public static partial Target Bind(IQueryCollection query);
            }
            """);

        CompilationHelper.AssertNoGeneratorErrors(result);
        Assert.DoesNotContain(result.Diagnostics, static x => x.Id.StartsWith("SAN", StringComparison.Ordinal));
    }

    [Fact]
    public void OverloadedBindMethodsAreSupported()
    {
        var result = CompilationHelper.RunGenerator(Head + """
            internal sealed class Target { public int Id { get; set; } }

            internal static partial class Binder
            {
                [Bind]
                public static partial Target Bind(IQueryCollection query);

                [Bind]
                public static partial Target Bind(IFormCollection form);
            }
            """);

        CompilationHelper.AssertNoGeneratorErrors(result);
        Assert.DoesNotContain(result.Diagnostics, static x => x.Id.StartsWith("SAN", StringComparison.Ordinal));
    }

    private static string TargetSource(string method) =>
        "#nullable enable\n" + Head + $$"""
            internal interface ITarget { int Id { get; set; } }

            internal sealed class ClassTarget : ITarget { public int Id { get; set; } }

            internal struct StructTarget : ITarget { public int Id { get; set; } }

            internal static partial class Binder<TX>
                where TX : ITarget
            {
                [Bind]
                public static partial {{method}};
            }
            """;

    private static string ConverterSource(string methods) =>
        "#nullable enable\n" + Head + $$"""
            internal sealed class Value;

            internal sealed class Target { public Value? Item { get; set; } }

            internal sealed class Converter
            {
                {{methods}}
            }

            internal static partial class Binder
            {
                [Bind]
                [BindConverter(typeof(Converter))]
                public static partial Target Bind(IQueryCollection query);
            }
            """;

    private static void AssertReported(string expectedId, string source)
    {
        var result = CompilationHelper.RunGenerator(source);

        Assert.Contains(result.Diagnostics, x => x.Id == expectedId);
    }
}
