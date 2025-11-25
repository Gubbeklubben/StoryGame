using api.StaticAnalysis;

namespace api.DTO.Response;

public class StaticAnalysisResultDto(int storyId, IEnumerable<Problem> problems)
{
    public int StoryId => storyId;
    
    public IEnumerable<Problem> Warnings => problems
        .Where(p => p.Type.GetSeverity() == Severity.Warning);
    public IEnumerable<Problem> Errors => problems
        .Where(p => p.Type.GetSeverity() == Severity.Error);
};