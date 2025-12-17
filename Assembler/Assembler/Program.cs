using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Assembler.Lexer;
using Assembler.Parser;
using static Assembler.Lexer.Token;
using Assembler.CodeGen;
using static Assembler.InstructionSet;

namespace Assembler
{
    class Program
    {
        private static readonly Dictionary<string, int> SymbolTable = new Dictionary<string, int>();

        private static readonly Dictionary<string, int> SectionLCs = new Dictionary<string, int>
        {
            { ".text", 0 },
            { ".data", 0 },
            { ".bss", 0 }
        };

        private static string CurrentSection = ".text";

        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: dotnet run -- <input_assembly_file>");
                return;
            }

            string sourceFilePath = args[0];
            if (!File.Exists(sourceFilePath))
            {
                Console.WriteLine($"Error: File not found at {sourceFilePath}");
                return;
            }

            string[] sourceLines = File.ReadAllLines(sourceFilePath);

            Console.WriteLine("--- PASS 1: Building Symbol Table ---");
            Pass1(sourceLines);

            Console.WriteLine("\nSymbol Table Contents:");
            foreach (var kvp in SymbolTable.OrderBy(k => k.Value))
            {
                Console.WriteLine($"  {kvp.Key}: 0x{kvp.Value:X4}");
            }

            Console.WriteLine("\n--- PASS 2: Generating Code ---");

            var machineSections = CodeGenerator.GenerateMachineCode(sourceLines, SymbolTable, SectionLCs);

            if (machineSections.ContainsKey(".text") && machineSections[".text"].Count > 0)
            {
                List<byte> machineCode = machineSections[".text"];
                string outputFileName = "Output/a.out";

                Directory.CreateDirectory("Output");
                File.WriteAllBytes(outputFileName, machineCode.ToArray());

                Console.WriteLine($"\nSUCCESS! Code Section (.text) size: {machineCode.Count} bytes.");
                Console.WriteLine($"Raw Machine code written to {outputFileName}");

                DisplayMachineCodeTable(sourceLines, machineCode);

                if (machineSections.ContainsKey(".data"))
                    Console.WriteLine($".data section size: {machineSections[".data"].Count} bytes");
                if (machineSections.ContainsKey(".bss"))
                    Console.WriteLine($".bss section size: {machineSections[".bss"].Count} bytes");
            }
            else
            {
                Console.WriteLine("\nFAILURE: No machine code generated in .text section.");
            }
        }

        private static void Pass1(string[] lines)
        {
            foreach (var key in SectionLCs.Keys.ToList())
            {
                SectionLCs[key] = 0;
            }
            SymbolTable.Clear();
            CurrentSection = ".text";

            for (int i = 0; i < lines.Length; i++)
            {
                List<Token> tokens = Lexer.Lexer.Tokenize(lines[i], i + 1);
                LineNode node = Parser.Parser.Parse(tokens);
                string mnemonic = node.Mnemonic?.Value.ToUpper() ?? string.Empty;

                if (mnemonic == "SECTION" && node.Operands.Count > 0)
                {
                    CurrentSection = node.Operands[0].Value.ToLower();
                    if (!SectionLCs.ContainsKey(CurrentSection))
                    {
                        SectionLCs[CurrentSection] = 0;
                    }
                    continue;
                }

                if (node.HasLabel && node.EquDefinition == null)
                {
                    string labelName = node.Label!.Value.TrimEnd(':').ToUpper();

                    if (mnemonic == "EXTERN" || mnemonic == "GLOBAL") continue;

                    if (SymbolTable.ContainsKey(labelName))
                    {
                        Console.WriteLine($"Error: Duplicate label '{labelName}' defined at line {i + 1}.");
                    }
                    else
                    {
                        SymbolTable[labelName] = SectionLCs[CurrentSection];
                    }
                }

                if (node.EquDefinition != null)
                {
                    int equValue = EvaluateEquExpression(node.EquDefinition.ExpressionTokens);
                    SymbolTable[node.EquDefinition.TargetLabel.Value.ToUpper()] = equValue;
                    continue;
                }

                if (node.IsCodeOrData)
                {
                    int instructionLength = CalculateInstructionLength(node);
                    SectionLCs[CurrentSection] += instructionLength;
                }
            }
        }

        private static void DisplayMachineCodeTable(string[] sourceLines, List<byte> machineCode)
        {
            int currentOffset = 0;
            Console.WriteLine("\n--- Machine Code Listing ---");
            Console.WriteLine("--------------------------------------------------------------------------");
            Console.WriteLine("| Address  | Machine Code       | Assembly Source");
            Console.WriteLine("--------------------------------------------------------------------------");

            foreach (string line in sourceLines)
            {
                int lineNumber = Array.IndexOf(sourceLines, line) + 1;
                List<Token> tokens = Lexer.Lexer.Tokenize(line, lineNumber);
                LineNode node = Parser.Parser.Parse(tokens);

                int length = 0;
                if (node.IsCodeOrData)
                {
                    length = CalculateInstructionLength(node);
                }

                string hexCode = "";
                if (length > 0 && currentOffset + length <= machineCode.Count)
                {
                    byte[] instructionBytes = machineCode.Skip(currentOffset).Take(length).ToArray();
                    hexCode = BitConverter.ToString(instructionBytes).Replace("-", " ");
                }

                string address = "";
                if (node.HasLabel && SymbolTable.TryGetValue(node.Label!.Value.TrimEnd(':').ToUpper(), out int labelAddress))
                {
                    address = $"0x{labelAddress:X4}";
                }
                else if (length > 0)
                {
                    address = $"0x{currentOffset:X4}";
                }

                string sourceLine = line.Trim();

                Console.WriteLine($"| {address,-8} | {hexCode,-18} | {sourceLine}");

                if (length > 0)
                {
                    currentOffset += length;
                }
            }
            Console.WriteLine("--------------------------------------------------------------------------");
        }

        private static int EvaluateEquExpression(List<Token> tokens)
        {
            if (tokens.Count >= 3 && tokens[0].Value == "$" && tokens[1].Value == "-")
            {
                string labelName = tokens[2].Value.ToUpper();
                if (SymbolTable.TryGetValue(labelName, out int labelAddress))
                {
                    int currentLC = SectionLCs[CurrentSection];
                    int size = currentLC - labelAddress;
                    if (tokens.Count > 4 && tokens[3].Value == "-" && int.TryParse(tokens[4].Value, out int trailingSub))
                    {
                        return size - trailingSub;
                    }
                    return size;
                }
            }
            if (tokens.Count == 1 && int.TryParse(tokens[0].Value, out int value)) return value;
            Console.WriteLine($"Error: Complex EQU expression failed to resolve at line {tokens[0].LineNumber}. Defaulting to 0.");
            return 0;
        }

        private static int EvaluateResbExpression(List<Token> tokens)
        {
            if (tokens.Count == 1 && int.TryParse(tokens[0].Value, out int value)) return value;
            if (tokens.Count >= 3)
            {
                int baseValue = 0;
                if (SymbolTable.TryGetValue(tokens[0].Value.ToUpper(), out int labelValue))
                {
                    baseValue = labelValue;
                }
                else if (int.TryParse(tokens[0].Value, out int numValue))
                {
                    baseValue = numValue;
                }
                if (tokens.Count > 2 && tokens[1].Value == "+" && int.TryParse(tokens[2].Value, out int modifier))
                {
                    return baseValue + modifier;
                }
            }
            Console.WriteLine($"Error: Complex RESB expression failed to resolve at line {tokens[0].LineNumber}. Defaulting to 0.");
            return 0;
        }

        private static int CalculateInstructionLength(LineNode node)
        {
            string mnemonic = node.Mnemonic!.Value.ToUpper();
            int operandCount = node.Operands.Count;

            if (mnemonic == "GLOBAL" || mnemonic == "EXTERN" || mnemonic == "SECTION" || mnemonic == "EQU") return 0;
            if (mnemonic == "DB" && operandCount > 0)
            {
                string operand = node.Operands[0].Value;
                if (operand.StartsWith("\"") && operand.EndsWith("\""))
                {
                    int stringLength = Encoding.ASCII.GetBytes(operand.Trim('"')).Length;
                    if (operandCount > 1 && node.Operands[1].Value == "0") stringLength += 1;
                    return stringLength;
                }
                return 1;
            }
            if (mnemonic == "DD") return 4;
            if (mnemonic == "RESB") return EvaluateResbExpression(node.Operands);

            switch (mnemonic)
            {
                case "RET":
                    return 1;

                case "PUSH":
                case "POP":
                case "INC":
                case "DEC":
                    if (operandCount == 1 && node.Operands[0].Type == TokenType.Register) return 1;
                    return 0;

                case "ADD":
                case "OR":
                case "ADC":
                case "SBB":
                case "AND":
                case "SUB":
                case "XOR":
                case "CMP":
                    if (operandCount == 2)
                    {
                        bool hasMemory = node.Operands.Any(t => t.Value.Contains("["));

                        if (!hasMemory && node.Operands[0].Type == TokenType.Register && node.Operands[1].Type == TokenType.Register)
                            return 2;

                        if (!hasMemory && node.Operands[0].Type == TokenType.Register && node.Operands[1].Type == TokenType.Number)
                            return 3;

                        if (hasMemory) return 3;

                        return 0;
                    }
                    return 0;

                case "MOV":
                    if (operandCount == 2 && node.Operands[0].Type == TokenType.Register && node.Operands[1].Type == TokenType.Number)
                        return 5;
                    if (operandCount >= 2 && node.Operands.Any(t => t.Value == "[")) return 11;
                    if (operandCount == 2 && node.Operands[0].Type == TokenType.Register && node.Operands[1].Type == TokenType.Register)
                        return 2;
                    return 0;

                case "INT":
                    return 2;

                case "CALL":
                case "JMP":
                    return 5;

                case "REP":
                    if (operandCount > 0 && node.Operands[0].Value.ToUpper() == "MOVSB") return 2;
                    return 0;

                default:
                    Console.WriteLine($"Warning: Unknown instruction '{mnemonic}' at line {node.Mnemonic!.LineNumber}. Assuming 0 bytes.");
                    return 0;
            }
        }
    }
}
