using System.Text.Json.Serialization;

namespace api.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "StatementType")]
[JsonDerivedType(typeof(AssignVariableStatement), typeDiscriminator: "AssignVariable")]
[JsonDerivedType(typeof(GotoStoryActStatement), typeDiscriminator: "GotoStoryAct")]
[JsonDerivedType(typeof(IfElseStatement), typeDiscriminator: "IfElse")]
public abstract class Statement
{
    /* For the best explanation of the Visitor design pattern
     * that I know of, go to https://craftinginterpreters.com/representing-code.html#working-with-trees
     * and read sections 5.3.1 and 5.3.2.
     */
    public interface IVoidVisitor
    {
        void VisitAssignVariable(AssignVariableStatement stmt);
        void VisitGotoStoryAct(GotoStoryActStatement stmt);
        void VisitIfElse(IfElseStatement stmt);
    }

    public abstract void Accept(IVoidVisitor visitor);
}

// Concrete implementations
[method: JsonConstructor]
public class AssignVariableStatement(string name, Expression value) : Statement
{
    public string Name { get; private set; } = name;

    public Expression Value { get; private set; } = value;

    public AssignVariableStatement(string name, bool value) : this(
        name,
        new Literal(value))
    { }

    public override void Accept(IVoidVisitor visitor)
    {
        visitor.VisitAssignVariable(this);
    }
}

[method: JsonConstructor]
public class GotoStoryActStatement(int storyActId) : Statement
{
    public int StoryActId { get; private set; } = storyActId;

    public override void Accept(IVoidVisitor visitor)
    {
        visitor.VisitGotoStoryAct(this);
    }
}

[method: JsonConstructor]
public class IfElseStatement(Expression condition, List<Statement> ifBranch, List<Statement> elseBranch) : Statement
{
    public Expression Condition { get; private set; } = condition;
    public List<Statement> IfBranch { get; private set; } = ifBranch;
    public List<Statement> ElseBranch { get; private set; } = elseBranch;

    public override void Accept(IVoidVisitor visitor)
    {
        visitor.VisitIfElse(this);
    }
}