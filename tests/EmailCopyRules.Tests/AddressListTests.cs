using EmailCopyRules.Core;

namespace EmailCopyRules.Tests;

public class AddressListTests
{
    [Theory]
    [InlineData(null, new string[0])]
    [InlineData(" ; ", new string[0])]
    [InlineData("a@x.ru", new[] { "a@x.ru" })]
    [InlineData(" a@x.ru;b@x.ru ;; c@x.ru; ", new[] { "a@x.ru", "b@x.ru", "c@x.ru" })]
    public void Parse_SplitsAndTrims(string? field, string[] expected) =>
        Assert.Equal(expected, AddressList.Parse(field));

    [Theory]
    [InlineData(new string[0], "")]
    [InlineData(new[] { "a@x.ru" }, "a@x.ru")]
    [InlineData(new[] { "a@x.ru", "b@x.ru", "c@x.ru" }, "a@x.ru; b@x.ru; c@x.ru;")]
    public void Format_FollowsTaskNotation(string[] addresses, string expected) =>
        Assert.Equal(expected, AddressList.Format(addresses));
}
