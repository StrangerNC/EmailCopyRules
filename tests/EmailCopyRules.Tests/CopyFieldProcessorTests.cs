using EmailCopyRules.Core;

namespace EmailCopyRules.Tests;

public class CopyFieldProcessorTests
{
    private readonly CopyFieldProcessor _processor = new(
    [
        new DomainRule
        {
            Domain = "tbank.ru",
            Exceptions = ["i.ivanov@tbank.ru"],
            Substitutions = ["t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru"],
        },
        new DomainRule
        {
            Domain = "alfa.com",
            Exceptions = ["s.sergeev@alfa.com", "a.andreev@alfa.com"],
            Substitutions = ["v.vladislavovich@alfa.com"],
        },
        new DomainRule
        {
            Domain = "vtb.ru",
            Substitutions = ["a.aleksandrov@vtb.ru"],
        },
    ]);

    private string ProcessCopy(string to, string copy) =>
        _processor.Process(new EmailMessage { To = to, Copy = copy }).Copy;

    [Fact]
    public void Example1_AddsAddress_WhenDomainMatchesAndNoException() =>
        Assert.Equal(
            "f.patit@buisness.com; v.vladislavovich@alfa.com;",
            ProcessCopy("q.qweshnikov@batut.com; w.petrov@alfa.com;", "f.patit@buisness.com;"));

    [Fact]
    public void Example2_AddsNothing_WhenExceptionPresent() =>
        Assert.Equal("i.ivanov@tbank.ru", ProcessCopy("t.kogni@acl.com", "i.ivanov@tbank.ru"));

    [Fact]
    public void Example3_RemovesSubstitutions_WhenExceptionPresent() =>
        Assert.Equal(
            "e.gras@tbank.ru",
            ProcessCopy(
                "t.kogni@acl.com; i.ivanov@tbank.ru",
                "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru"));

    [Fact]
    public void Example4_ChangesNothing_WhenNoDomainMatches() =>
        Assert.Equal("p.rivet@email.com", ProcessCopy("z.xcy@email.com", "p.rivet@email.com"));

    [Fact]
    public void AddsAllSubstitutions_WhenDomainIsOnlyInCopy() =>
        Assert.Equal(
            "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;",
            ProcessCopy("z.xcy@email.com", "e.gras@tbank.ru"));

    [Fact]
    public void FillsEmptyCopy_WithSingleAddressWithoutSeparator() =>
        Assert.Equal("a.aleksandrov@vtb.ru", ProcessCopy("user@vtb.ru", ""));

    [Fact]
    public void DoesNotDuplicateSubstitution_AlreadyInCopy() =>
        Assert.Equal(
            "t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;",
            ProcessCopy("e.gras@tbank.ru", "t.tbankovich@tbank.ru"));

    [Fact]
    public void DoesNotDuplicateSubstitution_AlreadyInTo() =>
        Assert.Equal("", ProcessCopy("a.aleksandrov@vtb.ru", ""));

    [Fact]
    public void AppliesRulesOfAllMatchedDomains() =>
        Assert.Equal(
            "v.vladislavovich@alfa.com; a.aleksandrov@vtb.ru;",
            ProcessCopy("w.petrov@alfa.com; user@vtb.ru", ""));

    [Fact]
    public void ExceptionAffectsOnlyItsOwnDomain() =>
        Assert.Equal(
            "v.vladislavovich@alfa.com",
            ProcessCopy("i.ivanov@tbank.ru; w.petrov@alfa.com", "t.tbankovich@tbank.ru"));

    [Fact]
    public void ComparesAddressesIgnoringCase() =>
        Assert.Equal("", ProcessCopy("I.Ivanov@TBANK.RU", "T.Tbankovich@Tbank.ru"));

    [Theory]
    [InlineData("user@mail.tbank.ru")]
    [InlineData("user@mytbank.ru")]
    [InlineData("tbank.ru")]
    [InlineData("user@")]
    public void DoesNotMatchSimilarDomainsOrMalformedAddresses(string to) =>
        Assert.Equal("", ProcessCopy(to, ""));

    [Fact]
    public void ChangesOnlyCopy()
    {
        var email = new EmailMessage
        {
            From = "from@tbank.ru",
            To = "user@vtb.ru; i.ivanov@tbank.ru; t.tbankovich@tbank.ru",
            Copy = "",
            BlindCopy = "w.petrov@alfa.com",
            Title = "Тема",
            Body = "Текст",
        };

        var result = _processor.Process(email);

        Assert.Equal(email with { Copy = "a.aleksandrov@vtb.ru" }, result);
    }
}
