using System.Text.Json.Serialization;

namespace StoryGameMVC.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$expr_type")]
[JsonDerivedType(typeof(Literal), "literal")]
[JsonDerivedType(typeof(Variable), "variable")]
public abstract class Expression
{
    /* For the best explanation of the Visitor design pattern
     * that I know of, go to https://craftinginterpreters.com/representing-code.html#working-with-trees
     * and read sections 5.3.1 and 5.3.2.
     */
    public interface IVoidVisitor
        // C# has no Void pseudo-type
    {
        void VisitLiteral(Literal expr);
        void VisitVariable(Variable expr);
    }
    public interface IVisitor<out TR>
    {
        TR VisitLiteral(Literal expr);
        TR VisitVariable(Variable expr);
    }
    
    public abstract void Accept(IVoidVisitor visitor);
    public abstract TR Accept<TR>(IVisitor<TR> visitor);
    
    // Concrete implementations
    public class Literal(bool value) : Expression
    {
        public readonly bool Value = value;
        
        public override void Accept(IVoidVisitor visitor)
        {
            visitor.VisitLiteral(this);
        }

        public override TR Accept<TR>(IVisitor<TR> visitor)
        {
            return visitor.VisitLiteral(this);
        }
    }

    public class Variable(string name) : Expression
    {
        public readonly string Name = name;
        
        public override void Accept(IVoidVisitor visitor)
        {
            visitor.VisitVariable(this);
        }

        public override TR Accept<TR>(IVisitor<TR> visitor)
        {
            return visitor.VisitVariable(this);
        }
    }
}