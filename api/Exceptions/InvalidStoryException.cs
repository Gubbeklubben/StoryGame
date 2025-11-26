namespace api.Exceptions;

/* Server should have a separate storage of valid, immutable stories,
 * but this is not implemented. Whenever things go badly because
 * an invalid story is being played, an instance of this exc is thrown
 * and a 500 response is returned.
 */
public class InvalidStoryException : Exception
{
    public InvalidStoryException() {}
    public InvalidStoryException(string? message) : base(message) {}
    public InvalidStoryException(string? message, Exception? innerException)
        : base(message, innerException) {}

    public string Title => "Invalid story";
}