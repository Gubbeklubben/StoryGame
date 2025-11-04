namespace api.Exceptions;

public class RootActNotSetException : Exception
{
    public RootActNotSetException(int storyId)
        : base($"Root story act not set for story {storyId}") {}

    public RootActNotSetException(string? message) : base(message) {}

    public RootActNotSetException(string? message, Exception? innerException)
        : base(message, innerException) {}
}