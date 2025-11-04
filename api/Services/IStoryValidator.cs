using api.Models;
using api.Models.Validation;

namespace api.Services;

public interface IStoryValidator
{
    ValidationReport Validate(Story story);
}