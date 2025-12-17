section .data
    prompt         db "Enter roll no: ", 0
    fmtin          db "%d", 0
    name_msg       db "Name: ", 0
    not_found_msg  db "Roll no not found.", 0

    ; Records: Format "roll_no,first_name,last_name,gender,course"
    rec1           db "1,Atharva,Birajdar,m,mca", 0
    rec2           db "2,Veera,Adungi,f,msc", 0

section .bss
    roll           resd 1   ; to store the integer input

section .text
    global main
    extern printf, scanf, puts

main:
    ; Display prompt "Enter roll no: "
    push prompt
    call printf
    add esp, 4

    ; Read roll number using scanf
    push roll
    push fmtin
    call scanf
    add esp, 8

    ; Load the input roll number from memory
    mov eax, [roll]
    cmp eax, 1
    je show_rec1
    cmp eax, 2
    je show_rec2

    ; If roll number not found, print error message.
    push not_found_msg
    call puts
    add esp, 4
    jmp exit_prog

show_rec1:
    ; For rec1: the first record is "1,Atharva,Birajdar,m,mca"
    ; We assume the first name "Atharva" starts at offset 2 (after "1,")
    push name_msg
    call printf
    add esp, 4

    push rec1+2
    call puts
    add esp, 4
    jmp exit_prog

show_rec2:
    ; For rec2: the first record is "2,Veera,Adungi,f,msc"
    ; We assume the first name "Veera" starts at offset 2 (after "2,")
    push name_msg
    call printf
    add esp, 4

    push rec2+2
    call puts
    add esp, 4
    jmp exit_prog

exit_prog:
    ret
