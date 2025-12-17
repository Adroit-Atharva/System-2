using System.Collections.Generic;
using System.Linq;
using Assembler.Lexer;
using static Assembler.Lexer.Token;

namespace Assembler.Parser
{
    public static class Parser
    {
        // Renamed from InstructionNode to LineNode to match the updated AST
        public static LineNode Parse(List<Token> tokens)
        {
            var node = new LineNode();
            
            // Filter out EndOfLine tokens and Separators (commas, etc.)
            // We KEEP Operator tokens (like '+', '-', '$') as they are needed for EQU expressions.
            var contentTokens = tokens
                .Where(t => t.Type != TokenType.EndOfLine && t.Type != TokenType.Separator)
                .ToList();

            if (!contentTokens.Any())
            {
                // Empty line or only comments
                return node;
            }

            int index = 0;
            
            // --- 1. Check for Optional Label ---
            if (contentTokens[index].Type == TokenType.Label)
            {
                node.Label = contentTokens[index];
                index++;
                
                // If line is just a label definition (e.g., "my_loop:")
                if (index >= contentTokens.Count)
                {
                    return node;
                }
            }
            
            // --- 2. Check for Mnemonic/Directive ---
            if (contentTokens[index].Type == TokenType.Mnemonic || contentTokens[index].Type == TokenType.Directive)
            {
                node.Mnemonic = contentTokens[index];
                index++;
            }
            else
            {
                // If the line has content but no recognized mnemonic/directive (e.g., starts with a register),
                // it is likely an error in the source, but we gather remaining tokens as operands anyway.
            }
            
            // --- 3. Handle EQU Directive (Special Case) ---
            // The EQU directive must be fully parsed into an EquNode
            if (node.Mnemonic?.Value.ToUpper() == "EQU")
            {
                // The tokens remaining after 'EQU' form the expression (e.g., $, -, name, -, 1)
                var expressionTokens = new List<Token>();
                while (index < contentTokens.Count)
                {
                    expressionTokens.Add(contentTokens[index]);
                    index++;
                }

                if (node.Label == null || expressionTokens.Count == 0)
                {
                    // This is a major assembly error: 'EQU' must have a label and an expression.
                    // For now, we skip creation of EquNode. A real assembler would throw here.
                    return node; 
                }

                // The label that precedes EQU is the symbol being defined
                node.EquDefinition = new EquNode(node.Label, expressionTokens);
                
                // Important: Clear Mnemonic and Label from the primary node 
                // to signal that this line is a resolved constant, not code/data
                node.Mnemonic = null;
                node.Label = null;
                
                return node;
            }
            
            // --- 4. Gather Operands (Standard Instructions/Directives) ---
            // All remaining tokens are treated as flat operands (including labels/numbers for MOV/JMP, etc.)
            while (index < contentTokens.Count)
            {
                node.Operands.Add(contentTokens[index]);
                index++;
            }

            return node;
        }
    }
}