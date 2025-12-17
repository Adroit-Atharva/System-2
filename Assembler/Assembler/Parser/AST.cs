using System.Collections.Generic;
using System.Linq;
using Assembler.Lexer;

namespace Assembler.Parser
{
    /// <summary>
    /// Represents a symbol defined via the EQU directive. 
    /// Its value is calculated in Pass 1 based on the expression.
    /// </summary>
    public class EquNode
    {
        public Token TargetLabel { get; } // e.g., 'len'
        
        // Stores the full expression, including operators and operands (e.g., $, -, name, -, 1)
        public List<Token> ExpressionTokens { get; }

        public EquNode(Token targetLabel, List<Token> expressionTokens)
        {
            TargetLabel = targetLabel;
            ExpressionTokens = expressionTokens;
        }

        public override string ToString()
        {
            return $"EQU Node: {TargetLabel.Value} = {string.Join(" ", ExpressionTokens.Select(t => t.Value))}";
        }
    }

    /// <summary>
    /// Represents a single line of assembly code (instruction, directive, or label).
    /// </summary>
    public class LineNode
    {
        // The optional label defined at the start of the line (e.g., 'start:')
        public Token? Label { get; set; } 

        // The instruction or directive token (e.g., MOV, JMP, DB, SECTION)
        public Token? Mnemonic { get; set; } 

        // A list of tokens representing the arguments/operands for instructions (e.g., EAX, 1)
        public List<Token> Operands { get; set; } = new List<Token>();
        
        // NEW: Used exclusively if the Mnemonic is EQU.
        public EquNode? EquDefinition { get; set; }

        // Property to easily check if this node defines a label
        public bool HasLabel => Label != null;
        
        // Property to check if this is an instruction/directive (excluding EQU which is handled separately)
        public bool IsCodeOrData => Mnemonic != null && EquDefinition == null;

        // Optional: Override ToString for debugging the parsed structure
        public override string ToString()
        {
            if (EquDefinition != null)
            {
                return EquDefinition.ToString();
            }

            string labelStr = HasLabel ? $"Label: {Label!.Value} | " : string.Empty;
            string mnemonicStr = Mnemonic?.Value ?? "N/A";
            string operandsStr = Operands.Count > 0 ? string.Join(", ", Operands.Select(op => op.Value)) : "None";
            
            return $"[{labelStr}Mnemonic: {mnemonicStr} | Operands: {operandsStr}]";
        }
    }
}