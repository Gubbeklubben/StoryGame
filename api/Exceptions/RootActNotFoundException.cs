namespace api.Exceptions;

public class RootActNotFoundException : Exception
{
    public RootActNotFoundException(int storyId)
        : base($"Root story act not found for story {storyId}") {}

    public RootActNotFoundException(string? message) : base(message) {}

    public RootActNotFoundException(string? message, Exception? innerException)
        : base(message, innerException) {}
}