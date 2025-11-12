using api.Models;
using api.StaticAnalysis;

namespace api.Services;

public interface IStoryValidator
{
    Result Validate(Story story);
}