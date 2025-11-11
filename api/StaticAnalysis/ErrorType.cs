namespace api.StaticAnalysis;

public enum ErrorType
{
    MissingRootStoryAct,
    UnusedStoryAct,
    UnreachableStoryAct,
    MissingGotoStoryActStatement,
    InvalidGotoStoryActStatement,
    UnreachableStatements
}