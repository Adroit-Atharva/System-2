section .data
    name db "Atharva",0
    len equ $-name - 1
section .bss
    revname resb len + 1
section .text
    global main
    extern puts

main:
    xor ecx, ecx
    mov ecx, len
    mov esi, name + len - 1
    mov edi, revname

repeat:
    std ;set direction flag = 1 i.e it decrements the register after string operations 
    lodsb
    cld ;sets direction flag = 0 i.e it increments the register after string operations
    stosb
    loop repeat ; decrements ecx till 0

cld


mov byte[edi], 0

print:
    push revname
    call puts 
    add esp, 4
    jmp return

return:
    ret


    