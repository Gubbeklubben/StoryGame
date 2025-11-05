using api.Models;
using api.Models.SemanticValidation;

namespace api.Services;

public interface ISemanticValidator
{
    ValidationReport Validate(Choice choice);
    ValidationReport Validate(Story story);
}