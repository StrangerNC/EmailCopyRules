using EmailCopyRules.Core;

string to, copy;

switch (args)
{
    case []:
        to = Ask("To: ");
        copy = Ask("Copy: ");
        Console.WriteLine();
        break;
    case [var toArg, var copyArg]:
        (to, copy) = (toArg, copyArg);
        break;
    default:
        Console.Error.WriteLine("Использование: EmailCopyRules.Console [\"<To>\" \"<Copy>\"]");
        return 1;
}

var rules = DomainRulesLoader.LoadFromFile(Path.Combine(AppContext.BaseDirectory, "rules.json"));
var result = new CopyFieldProcessor(rules).Process(new EmailMessage { To = to, Copy = copy });

Console.WriteLine($"To: {result.To}");
Console.WriteLine($"Copy: {result.Copy}");
return 0;

static string Ask(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine() ?? "";
}
