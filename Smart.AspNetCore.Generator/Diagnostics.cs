namespace Smart.AspNetCore.Generator;

using Microsoft.CodeAnalysis;

using SourceGenerateHelper;

internal static class Diagnostics
{
    public static DiagnosticDescriptor InvalidMethodDefinition { get; } = new(
        id: "SAN0001",
        title: "Invalid method definition",
        messageFormat: "[Bind] method must be static partial without an implementation. method=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor NotPartialContainingType { get; } = new(
        id: "SAN0002",
        title: "Containing type must be partial",
        messageFormat: "[Bind] containing type is not partial. type=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor GenericMethod { get; } = new(
        id: "SAN0003",
        title: "Bind method must not be generic",
        messageFormat: "[Bind] method must not be generic. method=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor InvalidMethodParameter { get; } = new(
        id: "SAN0004",
        title: "Invalid method parameter",
        messageFormat: "[Bind] method must take one string collection. method=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor NestedContainingType { get; } = new(
        id: "SAN0005",
        title: "Containing type must be a top-level type",
        messageFormat: "[Bind] containing type must not be nested or file-local. type=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor UnbindableTarget { get; } = new(
        id: "SAN0006",
        title: "Target cannot receive bound values",
        messageFormat: "Values bound to the target do not reach the caller (receive a struct by ref, or return it). method=[{0}], target=[{1}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor ReturnTypeMismatch { get; } = new(
        id: "SAN0007",
        title: "Return type does not match target",
        messageFormat: "Target cannot be returned as the return type. method=[{0}], target=[{1}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor AbstractTargetType { get; } = new(
        id: "SAN0008",
        title: "Target type must not be abstract",
        messageFormat: "Target type is abstract. type=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor NoParameterlessConstructor { get; } = new(
        id: "SAN0009",
        title: "Parameterless constructor required",
        messageFormat: "Target type cannot be created with a parameterless constructor (or has required members). type=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor ConverterNotReferable { get; } = new(
        id: "SAN0010",
        title: "Converter type cannot be referenced",
        messageFormat: "[BindConverter] type must be a closed type accessible from the bind class. type=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);

    public static DiagnosticDescriptor UnconvertibleProperty { get; } = new(
        id: "SAN0011",
        title: "Unconvertible property is not bound",
        messageFormat: "Property has no available converter. property=[{0}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public static DiagnosticDescriptor AmbiguousConverterMethod { get; } = new(
        id: "SAN0012",
        title: "Converter method is ambiguous",
        messageFormat: "Converter has multiple methods for the same type, and the first one is used. converter=[{0}], method=[{1}], type=[{2}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public static DiagnosticDescriptor HintNameCollision { get; } = new(
        id: "SAN0013",
        title: "Type name differs only in case",
        messageFormat: "Type name differs only in case from another type, and its source is not generated. type=[{0}], other=[{1}]",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: DiagnosticTags.NotSuppressible);
}
