namespace EmailCopyRules.Core;

public static class AddressList
{
    private const char Separator = ';';

    public static List<string> Parse(string? field) =>
        (field ?? "")
            .Split(Separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

    public static string Format(IReadOnlyCollection<string> addresses) =>
        addresses.Count > 1
            ? string.Join($"{Separator} ", addresses) + Separator
            : addresses.SingleOrDefault() ?? "";

    public static string? GetDomain(string address)
    {
        var at = address.LastIndexOf('@');
        return at > 0 && at < address.Length - 1 ? address[(at + 1)..] : null;
    }
}
