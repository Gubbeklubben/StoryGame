namespace api.Models.SemanticValidation;

public enum ErrorCode
{
    MissingRootStoryAct,
    UnusedStoryAct,
    UnreachableStoryAct,
    MissingGotoStoryActStatement,
    UnreachableStatements,
    VariableReadNotAssigned,
    VariableAssignedNotRead,
}