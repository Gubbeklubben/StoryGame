using System.Text.Json.Serialization;

namespace api.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "StatementType")]
[JsonDerivedType(typeof(AssignVariable), typeDiscriminator: "AssignVariable")]
[JsonDerivedType(typeof(GotoStoryAct), typeDiscriminator: "GotoStoryAct")]
[JsonDerivedType(typeof(IfElse), typeDiscriminator: "IfElse")]
public abstract class Statement
{
    /* For the best explanation of the Visitor design pattern
     * that I know of, go to https://craftinginterpreters.com/representing-code.html#working-with-trees
     * and read sections 5.3.1 and 5.3.2.
     */
    public interface IVoidVisitor
    {
        void VisitAssignVariable(AssignVariable stmt);
        void VisitGotoStoryAct(GotoStoryAct stmt);
        void VisitIfElse(IfElse stmt);
    }

    public interface IVisitor<out TR>
    {
        TR VisitAssignVariable(AssignVariable stmt);
        TR VisitGotoStoryAct(GotoStoryAct stmt);
        TR VisitIfElse(IfElse stmt);
    }

    public abstract void Accept(IVoidVisitor visitor);
    public abstract TR Accept<TR>(IVisitor<TR> visitor);
}

// Concrete implementations
[method: JsonConstructor]
public class AssignVariable(string name, Expression value) : Statement
{
    public string Name { get; private set; } = name;

    public Expression Value { get; private set; } = value;

    public AssignVariable(string name, bool value) : this(
        name,
        new Literal(value))
    { }

    public override void Accept(IVoidVisitor visitor)
    {
        visitor.VisitAssignVariable(this);
    }

    public override TR Accept<TR>(IVisitor<TR> visitor)
    {
        return visitor.VisitAssignVariable(this);
    }
}

[method: JsonConstructor]
public class GotoStoryAct(int storyActId) : Statement
{
    public int StoryActId { get; private set; } = storyActId;

    public override void Accept(IVoidVisitor visitor)
    {
        visitor.VisitGotoStoryAct(this);
    }

    public override TR Accept<TR>(IVisitor<TR> visitor)
    {
        return visitor.VisitGotoStoryAct(this);
    }
}

[method: JsonConstructor]
public class IfElse(
    Expression condition,
    List<Statement> ifBranch,
    List<Statement> elseBranch) : Statement
{
    public Expression Condition { get; private set; } = condition;
    public List<Statement> IfBranch { get; private set; } = ifBranch;
    public List<Statement> ElseBranch { get; private set; } = elseBranch;

    public override void Accept(IVoidVisitor visitor)
    {
        visitor.VisitIfElse(this);
    }

    public override TR Accept<TR>(IVisitor<TR> visitor)
    {
        return visitor.VisitIfElse(this);
    }
}