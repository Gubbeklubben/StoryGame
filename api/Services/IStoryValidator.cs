using api.Models;
using api.StaticAnalysis;

namespace api.Services;

public interface IStoryValidator
{
    IReadOnlyList<Error> Validate(Story story);
}