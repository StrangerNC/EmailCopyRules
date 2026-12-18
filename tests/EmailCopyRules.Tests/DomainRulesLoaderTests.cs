using EmailCopyRules.Core;

namespace EmailCopyRules.Tests;

public class DomainRulesLoaderTests
{
    [Fact]
    public void LoadsShippedRulesFile()
    {
        var rules = DomainRulesLoader.LoadFromFile(Path.Combine(AppContext.BaseDirectory, "rules.json"));

        Assert.Equal(["tbank.ru", "alfa.com", "vtb.ru"], rules.Select(r => r.Domain));
        Assert.Equal(["s.sergeev@alfa.com", "a.andreev@alfa.com"], rules[1].Exceptions);
        Assert.Equal(["t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru"], rules[0].Substitutions);
        Assert.Empty(rules[2].Exceptions);
    }

    [Fact]
    public void Parse_TreatsMissingListsAsEmpty()
    {
        var rule = Assert.Single(DomainRulesLoader.Parse("""[{ "domain": "x.ru" }]"""));

        Assert.Empty(rule.Exceptions);
        Assert.Empty(rule.Substitutions);
    }
}
