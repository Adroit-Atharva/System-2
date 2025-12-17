section .data ;contains all the initialized global data
    string db "Atharva",10,0
    len equ $-string
    msg db "Length is %d", 10,0

section .bss
    

section .text ;declaration of functions
    global main
    extern puts;gets puts function from an external source

main:
    xor ecx, ecx
    lodsb
    stosb

    ret