section .data
    num1 dd 10
    num2 dd 305419896
    msg  db "HELLO"

section .text
    global main

main:
    mov eax, 10
    mov ebx, 20
    add eax, ebx
    ret
