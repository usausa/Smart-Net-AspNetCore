namespace Smart.AspNetCore.Generator;

using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

using Microsoft.AspNetCore.Http;
using Microsoft.CodeAnalysis;

using Smart.AspNetCore.Binders;

using SourceGenerateHelper.Testing;

internal static class CompilationHelper
{
    private static GeneratorTestRunner Runner => GeneratorTestRunner
        .For<BindMethodGenerator>()
        .WithReference(typeof(BindAttribute).Assembly)
        .WithReference(typeof(IQueryCollection).Assembly);

    public static GeneratorResult RunGenerator(string source)
    {
        var result = Runner.Run(source);

        return new GeneratorResult(
            result.GeneratorDiagnostics.ToImmutableArray(),
            result.GeneratedSources,
            result.AllGeneratedText);
    }

    public static IReadOnlyList<string> GetProblemIds(string source) =>
        [.. Runner.GetProblems(source).Select(static x => x.Id)];

    public static void AssertNoGeneratorErrors(GeneratorResult result)
    {
        var errors = result.Diagnostics
            .Where(static x => x.Severity == DiagnosticSeverity.Error)
            .ToArray();

        Assert.True(errors.Length == 0, String.Join(Environment.NewLine, errors.Select(static x => x.ToString())));
    }

    public sealed record GeneratorResult(
        ImmutableArray<Diagnostic> Diagnostics,
        IReadOnlyDictionary<string, string> Sources,
        string GeneratedCode);

    public static IReadOnlyList<string> GetProblemIdsWithoutImplementationOutput(string source) =>
        [.. Runner.WithDisabledOutputs(IncrementalGeneratorOutputKind.Implementation).GetProblems(source).Select(static x => x.Id)];

    public static IncrementalRunResult RunIncremental(string source, string addedSource) =>
        Runner.WithTracking().RunIncremental(source, addedSource);

    public static IncrementalRunResult RunIncrementalEdit(string source, string editedSource) =>
        Runner.WithTracking().RunIncrementalEdit(source, editedSource);
}
