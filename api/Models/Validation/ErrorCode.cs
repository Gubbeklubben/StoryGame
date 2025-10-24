namespace StoryGameMVC.Models.Validation;

public enum ErrorCode
{
    IsolatedStoryAct,
    VariableReadNotAssigned,
    VariableAssignedNotRead,
    MissingGotoStatement,
    ConflictingGotoStatements
}