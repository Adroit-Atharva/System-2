section .data
    name db "Atharva",0
    len equ $-name - 1
section .bss
    cpname resb len + 1
section .text
    global main
    extern puts

main:
    xor ecx, ecx
    mov ecx, len + 1
    mov esi, name
    mov edi, cpname

repeat:
    rep movsb 

print:
    push cpname
    call puts
    add esp, 4
    jmp return

return:
    ret