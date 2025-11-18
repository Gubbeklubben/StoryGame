using System.Text.Json.Serialization;

namespace api.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "statementType")]
[JsonDerivedType(typeof(AssignVariable), typeDiscriminator: "AssignVariable")]
[JsonDerivedType(typeof(GotoStoryAct), typeDiscriminator: "GotoStoryAct")]
[JsonDerivedType(typeof(IfElse), typeDiscriminator: "IfElse")]
public abstract record Statement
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
public record AssignVariable(string Name, Literal Value) : Statement
{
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
public record GotoStoryAct(int StoryActId) : Statement
{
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
public record IfElse(
    Variable Condition,
    List<Statement> IfBranch,
    List<Statement> ElseBranch) : Statement
{
    public override void Accept(IVoidVisitor visitor)
    {
        visitor.VisitIfElse(this);
    }

    public override TR Accept<TR>(IVisitor<TR> visitor)
    {
        return visitor.VisitIfElse(this);
    }
}