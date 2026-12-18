namespace EmailCopyRules.Core;

public sealed class CopyFieldProcessor(IEnumerable<DomainRule> rules)
{
    private static readonly StringComparer Comparer = StringComparer.OrdinalIgnoreCase;

    private readonly IReadOnlyList<DomainRule> _rules = rules.ToList();

    public EmailMessage Process(EmailMessage email)
    {
        var to = AddressList.Parse(email.To);
        var copy = AddressList.Parse(email.Copy);

        var recipients = to.Concat(copy).ToHashSet(Comparer);
        var domains = recipients.Select(AddressList.GetDomain).OfType<string>().ToHashSet(Comparer);

        foreach (var rule in _rules.Where(r => domains.Contains(r.Domain)))
        {
            if (rule.Exceptions.Any(recipients.Contains))
            {
                copy.RemoveAll(address => rule.Substitutions.Contains(address, Comparer));
            }
            else
            {
                copy.AddRange(rule.Substitutions.Where(address => !recipients.Contains(address)));
            }
        }

        return email with { Copy = AddressList.Format(copy) };
    }
}
