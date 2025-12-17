namespace Assembler.Lexer
{
    public class Token
    {
        public enum TokenType
        {
            Mnemonic,
            Register,
            Label,
            Number,
            Directive,
            Separator,
            Operator,
            EndOfLine
        }

        public TokenType Type { get; }
        public string Value { get; }
        public int LineNumber { get; }

        public Token(TokenType type, string value, int lineNumber)
        {
            Type = type;
            Value = value;
            LineNumber = lineNumber;
        }

        public override string ToString()
        {
            return $"[{Type}: {Value}]";
        }
    }
}
