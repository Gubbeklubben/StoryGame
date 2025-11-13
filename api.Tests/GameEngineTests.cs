using api.Models;
using api.Services;

namespace api.Tests;

public class GameEngineTests
{
    [Fact]
    public void TestAssignVariable()
    {
        const string varName = "testVar";
        var gameState = new GameState(0, "AuthUserId");
        var gameEngine = new GameEngine();
        
        gameEngine.Execute([new AssignVariable(varName, true)], gameState);
        
        Assert.True(gameState.Environment[varName]);
    }
    
    [Fact]
    public void TestGotoStoryAct()
    {
        const int targetId = 10;
        var gameState = new GameState(0, "AuthUserId");
        var gameEngine = new GameEngine();
        
        gameEngine.Execute([new GotoStoryAct(targetId)], gameState);
        Assert.Equal(targetId, gameState.CurrentActId);
    }
    
    [Fact]
    public void TestEvaluateFalse()
    {
        const string varName = "condition";
        var statements = new List<Statement>
        {
            new AssignVariable(varName, false),
            new IfElse(
                new Variable(varName),
                [new AssignVariable("Failure", true)],
                [new AssignVariable("Success", true)])
        };
        var gameState = new GameState(0, "AuthUserId");
        var gameEngine = new GameEngine();
        
        gameEngine.Execute(statements, gameState);
        
        Assert.True(gameState.Environment["Success"]);
        Assert.Throws<KeyNotFoundException>(() => gameState.Environment["Failure"]);
    }
    
    [Fact]
    public void TestEvaluateTrue()
    {
        const string varName = "condition";
        var statements = new List<Statement>
        {
            new AssignVariable(varName, true),
            new IfElse(
                new Variable(varName),
                [new AssignVariable("Success", true)],
                [new AssignVariable("Failure", true)])
        };
        var gameState = new GameState(0, "AuthUserId");
        var gameEngine = new GameEngine();
        
        gameEngine.Execute(statements, gameState);
        
        Assert.True(gameState.Environment["Success"]);
        Assert.Throws<KeyNotFoundException>(() => gameState.Environment["Failure"]);
    }
    
    [Fact]
    public void TestEvaluateUndefined()
    {
        var ifStmt = new IfElse(
            new Variable("Undefined"),
            [new AssignVariable("Failure", true)],
            [new AssignVariable("Success", true)]);
        
        var gameState = new GameState(0, "AuthUserId");
        var gameEngine = new GameEngine();
        
        gameEngine.Execute([ifStmt], gameState);
        
        Assert.True(gameState.Environment["Success"]);
        Assert.Throws<KeyNotFoundException>(() => gameState.Environment["Failure"]);
    }


    [Fact]
    public void TestNestedIfElse()
    {
        var innerIfStmt = new IfElse(
            new Variable("Undefined"),
            [new AssignVariable("InnerIf", true)],
            [new AssignVariable("InnerElse", true)]);

        var outerIfStmt = new IfElse(
            new Variable("Undefined"),
            [new AssignVariable("OuterIf", true)],
            [innerIfStmt]);
        
        var gameState = new GameState(0, "AuthUserId");
        var gameEngine = new GameEngine();
        
        gameEngine.Execute([outerIfStmt], gameState);
        
        Assert.True(gameState.Environment["InnerElse"]);
        Assert.Throws<KeyNotFoundException>(() => gameState.Environment["InnerIf"]);
        Assert.Throws<KeyNotFoundException>(() => gameState.Environment["OuterIf"]);
    }


    [Fact]
    public void TestUnreachableStatementNotExecutedFlat()
    {
        var statements = new List<Statement>
        {
            new GotoStoryAct(10),
            new AssignVariable("Unreachable", true)
        };
        var gameState = new GameState(0, "AuthUserId");
        var gameEngine = new GameEngine();
        
        gameEngine.Execute(statements, gameState);
        
        Assert.Throws<KeyNotFoundException>(() => gameState.Environment["Unreachable"]);
    }
    
    [Fact]
    public void TestUnreachableStatementNotExecutedNested()
    {
        var innerIfStmt = new IfElse(
            new Variable("Undefined"),
            [],
            [new GotoStoryAct(10)]);

        var outerIfStmt = new IfElse(
            new Variable("Undefined"),
            [],
            [innerIfStmt]);
        
        var gameState = new GameState(0, "AuthUserId");
        var gameEngine = new GameEngine();
        
        gameEngine.Execute([outerIfStmt, new AssignVariable("Unreachable", true)], gameState);
        
        Assert.Throws<KeyNotFoundException>(() => gameState.Environment["Unreachable"]);
    }
}