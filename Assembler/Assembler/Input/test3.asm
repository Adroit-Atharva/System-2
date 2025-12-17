section .text
    global main

main:
    sub eax,ebx
loop_start:
    or edx,esi
    inc edx
    dec edi
    pop esi
end_label:
    sub edi,56
