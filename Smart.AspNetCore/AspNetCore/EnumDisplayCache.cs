namespace Smart.AspNetCore;

using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;

internal readonly record struct EnumDisplayMember<T>(T Value, string Name, DisplayAttribute? Display)
    where T : struct, Enum;

internal readonly record struct EnumDisplayEntry<T>(T Value, string Name, string Text)
    where T : struct, Enum;

internal sealed record EnumDisplayTable<T>(EnumDisplayEntry<T>[] Entries, FrozenDictionary<T, string> TextMap)
    where T : struct, Enum;

internal static class EnumDisplayCache<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>
    where T : struct, Enum
{
    private static readonly EnumDisplayMember<T>[] Members = CreateMembers();

    private static readonly EnumDisplayTable<T>? FixedTable = Array.Exists(Members, static x => x.Display?.ResourceType is not null) ? null : CreateTable();

    private static readonly FrozenDictionary<T, string>? FixedTextMap = FixedTable?.TextMap;

    private static readonly ConcurrentDictionary<string, EnumDisplayTable<T>> CultureTables = new();

    public static EnumDisplayEntry<T>[] Entries => GetTable().Entries;

    public static string GetText(T value)
    {
        return TryGetText(value, out var text) ? text : value.ToString();
    }

    private static bool TryGetText(T value, [NotNullWhen(true)] out string? text)
    {
        return FixedTextMap is not null ? FixedTextMap.TryGetValue(value, out text) : GetTable().TextMap.TryGetValue(value, out text);
    }

    private static EnumDisplayTable<T> GetTable()
    {
        return FixedTable ?? CultureTables.GetOrAdd(CultureInfo.CurrentUICulture.Name, static _ => CreateTable());
    }

    private static EnumDisplayMember<T>[] CreateMembers()
    {
        var values = Enum.GetValues<T>();
        var names = Enum.GetNames<T>();

        var members = new EnumDisplayMember<T>[values.Length];
        for (var i = 0; i < values.Length; i++)
        {
            var field = typeof(T).GetField(names[i], BindingFlags.Public | BindingFlags.Static);
            members[i] = new EnumDisplayMember<T>(values[i], names[i], field?.GetCustomAttribute<DisplayAttribute>());
        }

        return members;
    }

    private static EnumDisplayTable<T> CreateTable()
    {
        var entries = new EnumDisplayEntry<T>[Members.Length];
        var map = new Dictionary<T, string>(Members.Length);
        for (var i = 0; i < entries.Length; i++)
        {
            var member = Members[i];
            var text = member.Display?.GetName() ?? member.Name;
            entries[i] = new EnumDisplayEntry<T>(member.Value, member.Name, text);
            map.TryAdd(member.Value, text);
        }

        return new EnumDisplayTable<T>(entries, map.ToFrozenDictionary());
    }
}
