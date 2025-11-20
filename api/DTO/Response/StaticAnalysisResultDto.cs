using api.StaticAnalysis;

namespace api.DTO.Response;

public class StaticAnalysisResultDto(int storyId, bool ok, IEnumerable<Error> errors)
{
    public int StoryId { get; } = storyId;
    public bool Ok { get; } = ok;
    public IEnumerable<Error> Errors { get; } = errors;
};