section .data
    msg db "Atharva is a good boy",10,0
section .bss
    cnt resb 1
section .text
    global main
    extern printf

main:
    xor ebx, ebx ; used for setting flags
    xor ecx,ecx
    xor eax,eax  ; used for al and ah
    mov esi, msg
    mov al, " "
    mov ah, 0xA

loop_str:
    cmp byte[esi], 0
    je done ;jmp to done if we have reached end of the string 
    cmp al, [esi]
    je skip ; jump to skip if we ecounter a space
    cmp ah, [esi]
    je skip ; jump to skip if we encounter a new line
    jmp cntword ;if we encounter neither then jump to countword

; counts the word
cntword:
    cmp ebx, 1 ; checks if previous bit was a space or a new line, if yes then increase
    je increase
    inc esi ; if previous bit was a neither then inc esi and jmp back to loop
    jmp loop_str

increase:
    inc ecx ;increments value of ecx whenever 
    mov ebx, 0 
    inc esi
    jmp loop_str

skip: 
    mov ebx, 1
    inc esi
    jmp loop_str

done:
    push ecx
    call printf
    add esp,4
    ret

