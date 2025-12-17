section .data
    num dd 478
    msg db "The sum of digits is %d",10,0
section .bss
    sum resb 1
section .text
    global main, sum_digits
    extern printf

sum_digits:
    push ebp
    mov ebp, esp
    sub esp, 4

    mov edx, 0
    mov [ebp-4], edx
    mov ecx, 3

loop_sum:
    mov ebx, 10
    cdq
    idiv ebx
    add [ebp-4], edx
    loop loop_sum

    mov eax, [ebp-4]
    push eax
    push msg
    call printf
    add esp, 8

    mov esp, ebp
    pop ebp
    ret

main:
    xor eax, eax
    mov eax, dword[num]

    push eax
    call sum_digits
    add esp,4
    ret
