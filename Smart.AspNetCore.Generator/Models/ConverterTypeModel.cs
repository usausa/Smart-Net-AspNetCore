namespace Smart.AspNetCore.Generator.Models;

using SourceGenerateHelper;

internal sealed record ConverterTypeModel(
    string TypeName,
    string DisplayName,
    EquatableArray<ConverterMethodModel> Methods);
