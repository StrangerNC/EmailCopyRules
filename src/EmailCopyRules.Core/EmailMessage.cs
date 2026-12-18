namespace EmailCopyRules.Core;

public sealed record EmailMessage
{
    public string From { get; init; } = "";
    public string To { get; init; } = "";
    public string Copy { get; init; } = "";
    public string BlindCopy { get; init; } = "";
    public string Title { get; init; } = "";
    public string Body { get; init; } = "";
}
