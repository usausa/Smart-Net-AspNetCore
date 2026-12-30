namespace Smart.AspNetCore.Generator;

using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Smart.AspNetCore.Generator.Models;

using SourceGenerateHelper;

[Generator]
public sealed class BindMethodGenerator : IIncrementalGenerator
{
    private const string BindAttributeName = "Smart.AspNetCore.Binders.BindAttribute";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var methodProvider = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                BindAttributeName,
                static (syntax, _) => syntax is MethodDeclarationSyntax,
                static (context, _) => BindMethodModelBuilder.GetMethodModel(context))
            .Collect();

        context.ReportDiagnostics(methodProvider.SelectMany(static (methods, _) => SelectDiagnostics(methods)));

        var groups = methodProvider.SelectMany(static (methods, _) => SelectGroups(methods));
        context.RegisterSourceOutput(
            groups,
            static (context, group) => Execute(context, group));
    }

    private static IEnumerable<DiagnosticInfo> SelectDiagnostics(ImmutableArray<Result<MethodModel>> methods) =>
        methods.SelectDiagnostics()
            .Concat(methods.SelectValue().SelectMany(static x => x.Diagnostics))
            .Concat(FindHintNameCollisions(methods).Values.Select(static x => new DiagnosticInfo(Diagnostics.HintNameCollision, null, x.Item.TypeName, x.Other.TypeName)))
            .Distinct();

    private static ImmutableArray<MethodGroupModel> SelectGroups(ImmutableArray<Result<MethodModel>> methods)
    {
        var collisions = FindHintNameCollisions(methods);
        return methods.SelectValue()
            .Where(x => !collisions.ContainsKey(x.HintName))
            .GroupBy(static x => x.HintName)
            .Select(static x => new MethodGroupModel(x.Key, new EquatableArray<MethodModel>(x)))
            .ToImmutableArray();
    }

    private static IReadOnlyDictionary<string, (MethodModel Item, MethodModel Other)> FindHintNameCollisions(ImmutableArray<Result<MethodModel>> methods) =>
        HintNameBuilder.FindCollisions(methods.SelectValue(), static x => x.HintName);

    private static void Execute(SourceProductionContext context, MethodGroupModel group)
    {
        context.CancellationToken.ThrowIfCancellationRequested();

        using var builder = new SourceBuilder();
        BindMethodSourceBuilder.BuildSource(builder, group.Methods);
        context.AddSource(group.HintName, builder);
    }
}
