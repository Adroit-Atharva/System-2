using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static Assembler.Lexer.Token;

namespace Assembler.Lexer
{
    public static class Lexer
    {
        public static List<Token> Tokenize(string sourceLine, int lineNumber)
        {
            var tokens = new List<Token>();
            
            string cleanLine = PreProcessLine(sourceLine);
            if (string.IsNullOrWhiteSpace(cleanLine))
            {
                tokens.Add(new Token(TokenType.EndOfLine, string.Empty, lineNumber));
                return tokens;
            }

            cleanLine = cleanLine.Replace(",", " , ");
            cleanLine = cleanLine.Replace("+", " + ");
            cleanLine = cleanLine.Replace("-", " - ");
            cleanLine = cleanLine.Replace("*", " * ");
            cleanLine = cleanLine.Replace("/", " / ");
            cleanLine = cleanLine.Replace("$", " $ ");
            cleanLine = cleanLine.Replace("[", " [ ");
            cleanLine = cleanLine.Replace("]", " ] ");

            var parts = cleanLine
                .Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .ToList();

            foreach (var part in parts)
            {
                string upperPart = part.ToUpper();
                TokenType type = ClassifyPart(upperPart, part); 
                tokens.Add(new Token(type, part, lineNumber));
            }

            return tokens;
        }

        private static string PreProcessLine(string line)
        {
            int commentIndex = line.IndexOf(';');
            if (commentIndex != -1)
            {
                line = line.Substring(0, commentIndex);
            }
            return line.Trim();
        }

        private static TokenType ClassifyPart(string upperPart, string originalPart)
        {
            if (originalPart.EndsWith(":"))
            {
                return TokenType.Label;
            }
            
            if (originalPart == "[" || originalPart == "]")
            {
                return TokenType.Separator;
            }
            
            if (originalPart.StartsWith("\"") && originalPart.EndsWith("\""))
            {
                return TokenType.Number;
            }
            
            if (upperPart == ",")
            {
                return TokenType.Separator;
            }

            if (upperPart == "+" || upperPart == "-" || upperPart == "*" || upperPart == "/" || upperPart == "$")
            {
                return TokenType.Operator; 
            }
            
            if (InstructionSet.DirectiveByteSize.ContainsKey(upperPart))
            {
                return TokenType.Directive;
            }

            if (InstructionSet.OpcodeMap.ContainsKey(upperPart))
            {
                return TokenType.Mnemonic;
            }
            
            HashSet<string> requiredMnemonics = new HashSet<string>
            {
                "INT",
                "REP",
                "MOVSB",
                "GLOBAL",
                "EXTERN",
                "SUB",
                "OR",
                "INC",
                "DEC",
                "POP",
                "PUSH",
                "ADD",
                "XOR",
                "MOV",
                "RET",
                "CALL",
                "JMP",
                "JNE",
                "JE",
                "JL",
                "JG",
                "CMP",
                "ADC",
                "SBB"
            };

            if (requiredMnemonics.Contains(upperPart))
            {
                return TokenType.Mnemonic;
            }

            if (InstructionSet.RegisterMap.ContainsKey(upperPart))
            {
                return TokenType.Register;
            }

            if (IsNumber(upperPart))
            {
                return TokenType.Number;
            }
            
            return TokenType.Label; 
        }

        private static bool IsNumber(string part)
        {
            if (part.StartsWith("0X", StringComparison.OrdinalIgnoreCase))
            {
                return int.TryParse(part.Substring(2), System.Globalization.NumberStyles.HexNumber, null, out _);
            }
            return int.TryParse(part, out _);
        }
    }
}
