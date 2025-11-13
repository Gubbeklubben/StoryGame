using api.StaticAnalysis;

namespace api.DTO.Response;

public class StaticAnalysisResultDto(int storyId, bool ok, IEnumerable<Error> errors)
{
    public IEnumerable<object> ErrorTypes { get; } =
        Enum.GetValues(typeof(ErrorType))
            .Cast<ErrorType>()
            .Select(type => new
            {
                Ordinal = (int) type,
                Name = type.ToString()
            });

    public int StoryId { get; } = storyId;
    public bool Ok { get; } = ok;
    public IEnumerable<Error> Errors { get; } = errors;
};