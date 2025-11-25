using System.Text.RegularExpressions;

namespace api.StaticAnalysis;

public enum ProblemType
{
    MissingRootAct,
    UnusedAct,
    UnreachableAct,
    MissingGotoAct,
    InvalidGotoAct,
    UnreachableStatements
}

// Define extension methods for the above enum
public static partial class ProblemTypeExtensions
{
    public static Severity GetSeverity(this ProblemType type)
    {
        return type switch
        {
            ProblemType.MissingRootAct
                or ProblemType.MissingGotoAct
                or ProblemType.InvalidGotoAct => Severity.Error,
            _ => Severity.Warning
        };
    }

    public static string NameToTitleCase(this ProblemType type)
    {
        return UppercaseLetter().Replace(type.ToString(), " $1").Trim();
    }

    [GeneratedRegex("([A-Z])")]
    private static partial Regex UppercaseLetter();
}