using api.Models;
using api.StaticAnalysis;

namespace api.Services;

public interface IStoryValidator
{
    Result Validate(Choice choice);
    Result Validate(Story story);
}