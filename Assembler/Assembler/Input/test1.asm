section .data
    ; Placeholder data, not strictly used for addressing but for a complete section
    data_val dd 0xDEADBEEF

section .text
    global _start

_start:
    ; Setup registers for the memory calculation: [EBX + ESI * 4 + 0x10]
    mov ebx, 0x1000 ; Base address
    mov esi, 0x01   ; Index value (e.g., array index)

    ; *** The Instruction Requiring ModR/M and SIB ***
    ; Move the 32-bit constant into the complex memory address
    mov dword [ebx + esi * 4 + 0x10], 0x12345678

    ; Exit program
    mov eax, 1
    xor ebx, ebx
    int 0x80
