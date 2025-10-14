using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace StoryGameMVC.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$stmt_type")]
[JsonDerivedType(typeof(AssignVariable), typeDiscriminator: "assign_variable")]
[JsonDerivedType(typeof(GotoStoryAct), typeDiscriminator: "goto_story_act")]
[JsonDerivedType(typeof(IfElse), typeDiscriminator: "if_else")]
public abstract class Statement
{
    /* For the best explanation of the Visitor design pattern
     * that I know of, go to https://craftinginterpreters.com/representing-code.html#working-with-trees
     * and read sections 5.3.1 and 5.3.2.
     */
    public interface IVoidVisitor {
        void VisitAssignVariable(AssignVariable stmt);
        void VisitGotoStoryAct(GotoStoryAct stmt);
        void VisitIfElse(IfElse stmt);
    }
    
    public abstract void Accept(IVoidVisitor visitor);
    
    // Concrete implementations
    public class AssignVariable : Statement
    {
        public readonly string Name;
        public readonly Expression Value;
        
        [JsonConstructor]
        [SuppressMessage("ReSharper", "ConvertToPrimaryConstructor",
                         Justification = "Annotate JsonConstructor")]
        public AssignVariable(string name, Expression value)
        {
            Name = name;
            Value = value;
        }
        
        public AssignVariable(string name, bool value) : this(
            name,
            new Expression.Literal(value)) {}

        public override void Accept(IVoidVisitor visitor)
        {
            visitor.VisitAssignVariable(this);
        }
    }

    public class GotoStoryAct(int storyActId) : Statement
    {
        public readonly int StoryActId = storyActId;
        
        public override void Accept(IVoidVisitor visitor)
        {
            visitor.VisitGotoStoryAct(this);
        }
    }

    public class IfElse(
        Expression condition,
        IEnumerable<Statement> ifBranch,
        IEnumerable<Statement> elseBranch) : Statement
    {
        public readonly Expression Condition = condition;
        public readonly IEnumerable<Statement> IfBranch = ifBranch;
        public readonly IEnumerable<Statement> ElseBranch = elseBranch;
        
        public override void Accept(IVoidVisitor visitor)
        {
            visitor.VisitIfElse(this);
        }
    }
}