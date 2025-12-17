; minimal_test.asm - ONLY uses supported instructions

; DATA Section (Test DD/DB)
data_area:
    dd 12345678       ; Directive DD: 4 bytes
    db 1              ; Directive DB: 1 byte

; CODE Section (Test JMP, MOV, RET)
_start:
    ; 1. MOV instruction (MOV Reg, Imm32 - Supported format)
    mov eax, 0x1A     ; 5 bytes (B8 + 4 bytes)
    
    ; 2. JMP instruction (tests forward reference)
    jmp forward_jump  ; 5 bytes (E9 + 4 bytes displacement)
    
    ; 3. Data definition (will be skipped by JMP)
    dd 0xFF           ; 4 bytes
    
forward_jump:
    ; 4. MOV instruction (another supported format)
    mov ebx, 0x05     ; 5 bytes (BB + 4 bytes)
    
    ; 5. RET instruction (tests simple 1-byte instruction)
    ret               ; 1 byte (C3)
    
; Expected Total Length: 4 + 1 + 5 + 5 + 4 + 5 + 1 = 25 bytes
