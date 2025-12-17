# Simple Two-Pass Assembler (x86 Subset)

This project is a custom-built, two-pass assembler implemented in C# for translating a focused subset of 32-bit x86 assembly language into raw machine code (bytecode). It is designed primarily as an educational tool to demonstrate the core logic of instruction processing, symbol resolution, and binary code emission.

## 📝 Features

* **Two-Pass Architecture:** Ensures full forward-referencing capability by separating address resolution from code generation.
    * **Pass 1:** Builds the **Symbol Table** and calculates exact instruction lengths to determine the Location Counter (LC).
    * **Pass 2:** Generates the final machine code bytes using the resolved addresses.
* **Instruction Support (32-bit Registers):** Includes essential instructions for data manipulation and control flow:
    * `MOV`, `PUSH`, `POP`, `INC`, `DEC`
    * `ADD`, `SUB`, `XOR`, `OR`, `ADC`, `SBB`, `CMP`
    * `JMP`, `CALL`, `RET`, `INT`
* **Addressing Modes:** Supports Reg-to-Reg, Reg-to-Immediate, and complex **SIB (Scale-Index-Base)** memory addressing (e.g., `mov eax, [ebx+ecx*4]`).
* **Directives:** Handles section definitions (`.text`, `.data`), data definitions (`DB`, `DD`), and symbolic constants (`EQU`).

##Execution

To run the assembler on an assembly source file (`.asm`), use the following command structure:

bash
dotnet run -- <input_assembly_file>
