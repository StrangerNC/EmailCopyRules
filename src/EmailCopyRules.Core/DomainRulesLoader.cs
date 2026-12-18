using System.Text.Json;

namespace EmailCopyRules.Core;

public static class DomainRulesLoader
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static IReadOnlyList<DomainRule> LoadFromFile(string path) => Parse(File.ReadAllText(path));

    public static IReadOnlyList<DomainRule> Parse(string json) =>
        JsonSerializer.Deserialize<List<DomainRule>>(json, Options)
        ?? throw new JsonException("Список правил пуст.");
}
