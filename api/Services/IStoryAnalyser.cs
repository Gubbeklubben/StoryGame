using api.Models;
using api.StaticAnalysis;

namespace api.Services;

public interface IStoryAnalyser
{
    IReadOnlyList<Problem> Analyse(Story story);
}