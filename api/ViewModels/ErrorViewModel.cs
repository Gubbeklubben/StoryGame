namespace StoryGameMVC.ViewModels;

public class ErrorViewModel(
    string? requestId,
    string? message)
{
    public readonly string? RequestId = requestId;
    public readonly string? Message = message;
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}