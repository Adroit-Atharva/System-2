section .data
    arr dd 10,20,30,40,50
    len dd 5
    msg db "sum of array is %d",10,0 
section .bss
    sum resd 1
section .text
    global main
    extern printf

main:
    mov esi, arr
    xor ebx,ebx
    xor ecx, ecx
    xor eax, eax
    xor edx, edx
    mov edx, [len]
lp:
    ;add esi, 4
    imul ebx, ecx, 4 ;imul destination,source and then immediate operand
    ;add esi, ebx ;here the value of esi shouldn't change
    add eax, [esi + ebx] ; like this the value of esi changes temporarily this works perfectly
    ; the scale is 4, index is ecx, base is esi
    inc ecx
    cmp ecx, edx
    jge print ;jump to print if ecx is greater than or equal edx
    jmp lp ; if not continue with the loop

print:
    mov dword[sum], eax
    push dword[sum]
    push msg
    call printf
    add esp, 8
    jmp return

return:
    ret


