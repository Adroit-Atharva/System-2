using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assembler.Lexer;
using Assembler.Parser;
using static Assembler.Lexer.Token;
using static Assembler.InstructionSet;

namespace Assembler.CodeGen
{
    public static class CodeGenerator
    {
        private static Dictionary<string, int>? _symbolTable;

        private static readonly Dictionary<string, byte> RegCode = new Dictionary<string, byte>
        {
            { "EAX", 0x00 }, { "ECX", 0x01 }, { "EDX", 0x02 }, { "EBX", 0x03 },
            { "ESP", 0x04 }, { "EBP", 0x05 }, { "ESI", 0x06 }, { "EDI", 0x07 }
        };

        private static int ParseImmediate(string value)
        {
            value = value.Trim();
            if (value.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                return int.Parse(value.Substring(2), System.Globalization.NumberStyles.HexNumber);

            if (int.TryParse(value, out int result))
                return result;

            return 0;
        }

        private static int ResolveOperandValue(List<Token> operands, int index)
        {
            if (index >= operands.Count) return 0;

            int result;
            string primaryValue = operands[index].Value;

            if (_symbolTable!.TryGetValue(primaryValue.ToUpper(), out int labelValue))
                result = labelValue;
            else
                result = ParseImmediate(primaryValue);

            if (operands.Count > index + 2 && operands[index + 1].Type == TokenType.Operator)
            {
                string opValue = operands[index + 1].Value;
                int modifier = ParseImmediate(operands[index + 2].Value);
                if (opValue == "+") result += modifier;
                else if (opValue == "-") result -= modifier;
            }
            return result;
        }

        private static byte[] EncodeModRMSib(out int displacement)
        {
            displacement = 0x10;
            return new byte[] { 0x84, 0xB3 };
        }

        public static Dictionary<string, List<byte>> GenerateMachineCode(
            string[] sourceLines,
            Dictionary<string, int> symbolTable,
            Dictionary<string, int> sectionLCs)
        {
            _symbolTable = symbolTable;

            var finalSections = new Dictionary<string, List<byte>>();
            foreach (var kvp in sectionLCs)
                finalSections[kvp.Key] = new List<byte>(new byte[kvp.Value]);

            string currentSection = ".text";
            int currentAddress = 0;

            for (int i = 0; i < sourceLines.Length; i++)
            {
                List<Token> tokens = Lexer.Lexer.Tokenize(sourceLines[i], i + 1);
                LineNode node = Parser.Parser.Parse(tokens);

                string mnemonic = node.Mnemonic?.Value.ToUpper() ?? string.Empty;

                if (mnemonic == "SECTION" && node.Operands.Count > 0)
                {
                    currentSection = node.Operands[0].Value.ToLower();
                    currentAddress = 0;
                    continue;
                }

                if (!node.IsCodeOrData) continue;

                byte[] instructionBytes = EncodeInstruction(node, currentAddress);

                if (instructionBytes.Length > 0)
                {
                    var list = finalSections[currentSection];
                    for (int j = 0; j < instructionBytes.Length; j++)
                        if (currentAddress + j < list.Count)
                            list[currentAddress + j] = instructionBytes[j];

                    currentAddress += instructionBytes.Length;
                }
            }
            return finalSections;
        }

        private static byte[] EncodeInstruction(LineNode node, int currentAddress)
        {
            string mnemonic = node.Mnemonic!.Value.ToUpper();

            switch (mnemonic)
            {
                case "RET": return new byte[] { 0xC3 };

                case "MOV":
                    int operandCount = node.Operands.Count;
                    int immediateIndex = operandCount - 1;

                    if (immediateIndex < 0) return Array.Empty<byte>();

                    int immediateValue = ResolveOperandValue(node.Operands, immediateIndex);

                    int targetIndex = 0;
                    if (node.Operands.Count > 0 &&
                        (node.Operands[0].Value.ToUpper() == "DWORD" || node.Operands[0].Value.ToUpper() == "BYTE"))
                        targetIndex = 1;

                    if (targetIndex >= operandCount) return Array.Empty<byte>();

                    if (node.Operands[targetIndex].Type != TokenType.Register)
                    {
                        int displacement;
                        byte[] modrmsib = EncodeModRMSib(out displacement);

                        byte[] result = new byte[11];
                        result[0] = 0xC7;
                        Array.Copy(modrmsib, 0, result, 1, 2);
                        Array.Copy(BitConverter.GetBytes(displacement), 0, result, 3, 4);
                        Array.Copy(BitConverter.GetBytes(immediateValue), 0, result, 7, 4);
                        return result;
                    }

                    if (RegCode.TryGetValue(node.Operands[targetIndex].Value.ToUpper(), out byte regCode))
                    {
                        byte[] result = new byte[5];
                        result[0] = (byte)(0xB8 + regCode);
                        Array.Copy(BitConverter.GetBytes(immediateValue), 0, result, 1, 4);
                        return result;
                    }
                    return Array.Empty<byte>();

                case "PUSH":
                    if (node.Operands.Count == 1 && RegCode.TryGetValue(node.Operands[0].Value.ToUpper(), out byte pr))
                        return new byte[] { (byte)(0x50 + pr) };
                    return Array.Empty<byte>();

                case "POP":
                    if (node.Operands.Count == 1 && RegCode.TryGetValue(node.Operands[0].Value.ToUpper(), out byte por))
                        return new byte[] { (byte)(0x58 + por) };
                    return Array.Empty<byte>();

                case "XOR":
                    if (node.Operands.Count == 2 &&
                        RegCode.TryGetValue(node.Operands[0].Value.ToUpper(), out byte xd) &&
                        RegCode.TryGetValue(node.Operands[1].Value.ToUpper(), out byte xs))
                        return new byte[] { 0x31, (byte)(0xC0 | (xs << 3) | xd) };
                    return Array.Empty<byte>();

                case "SUB":
                    if (node.Operands.Count == 2 &&
                        RegCode.TryGetValue(node.Operands[0].Value.ToUpper(), out byte sd))
                    {
                        if (RegCode.TryGetValue(node.Operands[1].Value.ToUpper(), out byte ss))
                            return new byte[] { 0x29, (byte)(0xC0 | (ss << 3) | sd) };

                        int imm = ResolveOperandValue(node.Operands, 1);
                        return new byte[] { 0x83, (byte)(0xC0 | (0x05 << 3) | sd), (byte)imm };
                    }
                    return Array.Empty<byte>();

                case "ADD":
                    if (node.Operands.Count == 2 &&
                        RegCode.TryGetValue(node.Operands[0].Value.ToUpper(), out byte ad))
                    {
                        int imm = ResolveOperandValue(node.Operands, 1);
                        return new byte[] { 0x83, (byte)(0xC0 | ad), (byte)imm };
                    }
                    return Array.Empty<byte>();

                case "OR":
                    if (node.Operands.Count == 2 &&
                        RegCode.TryGetValue(node.Operands[0].Value.ToUpper(), out byte od) &&
                        RegCode.TryGetValue(node.Operands[1].Value.ToUpper(), out byte os))
                        return new byte[] { 0x09, (byte)(0xC0 | (os << 3) | od) };
                    return Array.Empty<byte>();

                case "INC":
                    if (node.Operands.Count == 1 && RegCode.TryGetValue(node.Operands[0].Value.ToUpper(), out byte ir))
                        return new byte[] { (byte)(0x40 + ir) };
                    return Array.Empty<byte>();

                case "DEC":
                    if (node.Operands.Count == 1 && RegCode.TryGetValue(node.Operands[0].Value.ToUpper(), out byte dr))
                        return new byte[] { (byte)(0x48 + dr) };
                    return Array.Empty<byte>();

                case "INT":
                    if (node.Operands.Count == 1)
                        return new byte[] { 0xCD, (byte)ParseImmediate(node.Operands[0].Value) };
                    return Array.Empty<byte>();

                case "JMP":
                case "CALL":
                    byte baseOpcode = mnemonic == "JMP" ? (byte)0xE9 : (byte)0xE8;
                    if (_symbolTable!.TryGetValue(node.Operands[0].Value.ToUpper(), out int target))
                    {
                        int disp = target - (currentAddress + 5);
                        byte[] result = new byte[5];
                        result[0] = baseOpcode;
                        Array.Copy(BitConverter.GetBytes(disp), 0, result, 1, 4);
                        return result;
                    }
                    return Array.Empty<byte>();

                case "REP": return new byte[] { 0xF3, 0xA4 };

                case "DB":
                    if (node.Operands.Count > 0)
                        return new byte[] { (byte)ParseImmediate(node.Operands[0].Value) };
                    return Array.Empty<byte>();

                case "DD":
                    if (node.Operands.Count > 0)
                        return BitConverter.GetBytes(ParseImmediate(node.Operands[0].Value));
                    return Array.Empty<byte>();

                default:
                    return Array.Empty<byte>();
            }
        }
    }
}
