namespace EmailCopyRules.Core;

public sealed record DomainRule
{
    public required string Domain { get; init; }

    public IReadOnlyList<string> Exceptions { get; init; } = [];

    public IReadOnlyList<string> Substitutions { get; init; } = [];
}
