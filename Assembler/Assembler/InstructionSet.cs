using System.Collections.Generic;

namespace Assembler
{
    public static class InstructionSet
    {
        public static readonly Dictionary<string, string> OpcodeMap = new Dictionary<string, string>
        {
            { "RET", "C3" },
            { "JMP", "E9" },
            { "CALL", "E8" },

            { "ADD", "01" },
            { "SUB", "29" },
            { "ADC", "11" },
            { "SBB", "19" },
            { "XOR", "31" },
            { "OR",  "09" },
            { "AND", "21" },
            { "CMP", "39" },

            { "MOV", "89" },

            { "MOV_IMM", "B8" },
            { "ADD_IMM", "83" },
            { "SUB_IMM", "83" },
            { "CMP_IMM", "83" },

            { "INC", "40" },
            { "DEC", "48" },

            { "PUSH", "50" },
            { "POP", "58" },

            { "INT", "CD" },

            { "REP", "F3" },
            { "MOVSB", "A4" }
        };

        public static readonly Dictionary<string, byte> RegisterMap = new Dictionary<string, byte>
        {
            { "EAX", 0x00 },
            { "ECX", 0x01 },
            { "EDX", 0x02 },
            { "EBX", 0x03 },
            { "ESP", 0x04 },
            { "EBP", 0x05 },
            { "ESI", 0x06 },
            { "EDI", 0x07 }
        };

        public static readonly Dictionary<string, int> DirectiveByteSize = new Dictionary<string, int>
        {
            { "DB", 1 },
            { "DW", 2 },
            { "DD", 4 },

            { "RESB", 0 },
            { "RESW", 0 },
            { "RESD", 0 },

            { "SECTION", 0 },
            { "GLOBAL", 0 },
            { "EXTERN", 0 },
            { "EQU", 0 },
            { "TIMES", 0 }
        };
    }
}
