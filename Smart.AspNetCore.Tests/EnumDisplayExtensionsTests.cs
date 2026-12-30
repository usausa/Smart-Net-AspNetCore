namespace Smart.AspNetCore;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

using Microsoft.AspNetCore.Mvc.Rendering;

public static class DisplayResources
{
    public static string Localized => "ResourceText";

    public static string CultureName => $"Culture:{CultureInfo.CurrentUICulture.Name}";
}

internal enum SampleStatus
{
    [Display(Name = "DisplayText")]
    HasDisplay,

    [Display(Name = nameof(DisplayResources.Localized), ResourceType = typeof(DisplayResources))]
    HasResource,

    [Description("DescriptionText")]
    HasDescriptionOnly,

    NoAttribute
}

internal enum SampleCulture
{
    [Display(Name = nameof(DisplayResources.CultureName), ResourceType = typeof(DisplayResources))]
    HasResource,

    [Display(Name = "DisplayText")]
    HasDisplay,

    NoAttribute
}

[Flags]
internal enum SampleModes
{
    None = 0,
    First = 1,
    Second = 2
}

internal enum SampleAlias
{
    Zero,
    Primary,
    Alias = Primary,
    Other
}

internal static class CultureHelper
{
    public static T Use<T>(string name, Func<T> func)
    {
        var culture = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(name);
        try
        {
            return func();
        }
        finally
        {
            CultureInfo.CurrentUICulture = culture;
        }
    }
}

internal static class SelectListAssert
{
    public static string Values(IEnumerable<SelectListItem> items) =>
        String.Join(',', items.Select(static x => x.Value));

    public static string Texts(IEnumerable<SelectListItem> items) =>
        String.Join(',', items.Select(static x => x.Text));
}

//--------------------------------------------------------------------------------
// Test
//--------------------------------------------------------------------------------

public sealed class EnumDisplayExtensionsTests
{
    [Fact]
    public void WhenDisplayAttributeExistsThenNameIsUsed()
    {
        Assert.Equal("DisplayText", SampleStatus.HasDisplay.GetDisplayName());
    }

    [Fact]
    public void WhenDisplayAttributeHasResourceTypeThenResourceValueIsUsed()
    {
        Assert.Equal("ResourceText", SampleStatus.HasResource.GetDisplayName());
    }

    [Fact]
    public void WhenUiCultureChangesThenResourceValueFollows()
    {
        Assert.Equal("Culture:ja-JP", CultureHelper.Use("ja-JP", static () => SampleCulture.HasResource.GetDisplayName()));
        Assert.Equal("Culture:en-US", CultureHelper.Use("en-US", static () => SampleCulture.HasResource.GetDisplayName()));
        Assert.Equal("Culture:ja-JP", CultureHelper.Use("ja-JP", static () => SampleCulture.HasResource.GetDisplayName()));
    }

    [Fact]
    public void WhenUiCultureIsSameThenResourceValueIsReused()
    {
        var first = CultureHelper.Use("fr-FR", static () => SampleCulture.HasResource.GetDisplayName());
        var second = CultureHelper.Use("fr-FR", static () => SampleCulture.HasResource.GetDisplayName());

        Assert.Same(first, second);
    }

    [Fact]
    public void WhenUiCultureChangesThenLiteralNameIsKept()
    {
        Assert.Equal("DisplayText", CultureHelper.Use("ja-JP", static () => SampleCulture.HasDisplay.GetDisplayName()));
        Assert.Equal("DisplayText", CultureHelper.Use("en-US", static () => SampleCulture.HasDisplay.GetDisplayName()));
        Assert.Equal(nameof(SampleCulture.NoAttribute), CultureHelper.Use("en-US", static () => SampleCulture.NoAttribute.GetDisplayName()));
    }

    [Fact]
    public void WhenOnlyDescriptionAttributeExistsThenMemberNameIsUsed()
    {
        Assert.Equal(nameof(SampleStatus.HasDescriptionOnly), SampleStatus.HasDescriptionOnly.GetDisplayName());
    }

    [Fact]
    public void WhenNoAttributeExistsThenMemberNameIsUsed()
    {
        Assert.Equal(nameof(SampleStatus.NoAttribute), SampleStatus.NoAttribute.GetDisplayName());
    }

    [Fact]
    public void WhenValueIsUndefinedThenToStringIsUsed()
    {
        Assert.Equal("999", ((SampleStatus)999).GetDisplayName());
    }

    [Fact]
    public void WhenValueIsCombinedFlagsThenToStringIsUsed()
    {
        Assert.Equal("First, Second", (SampleModes.First | SampleModes.Second).GetDisplayName());
    }

    [Fact]
    public void WhenValueIsSingleFlagThenMemberNameIsUsed()
    {
        Assert.Equal(nameof(SampleModes.First), SampleModes.First.GetDisplayName());
    }

    [Fact]
    public void WhenEnumHasAliasedMemberThenResolutionDoesNotThrow()
    {
        Assert.True(SampleAlias.Primary.GetDisplayName() is nameof(SampleAlias.Primary) or nameof(SampleAlias.Alias));
        Assert.Equal(nameof(SampleAlias.Other), SampleAlias.Other.GetDisplayName());
    }
}
