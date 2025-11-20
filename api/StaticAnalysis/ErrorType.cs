namespace api.StaticAnalysis;

public enum ErrorType
{
    MissingRootAct,
    UnusedAct,
    UnreachableAct,
    MissingGotoActStatement,
    InvalidGotoActStatement,
    UnreachableStatements
}