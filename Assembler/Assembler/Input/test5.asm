section .data
    array dd 1, 2, 3, 4, 5, 6, 7, 8, 9, 10  ; 10 dword elements
    matrix times 4 dd 1, 2, 3, 4            ; 4x4 matrix

section .text
    global main

main:
    ; Example 1: Base + Index * Scale + Displacement
    ; mov eax, [ebx + esi*4 + 16]
    ; This accesses array element at index esi (scaled by 4 for dwords)
    mov ebx, array          ; Base address of array
    mov esi, 2              ; Index = 2 (3rd element)
    mov eax, [ebx + esi*4]  ; eax = array[2] = 3
    
    ; Example 2: Base + Index * Scale (no displacement)
    ; mov edx, [ebp + edi*2]
    ; Accessing a word array (scale 2 for words)
    mov ebp, array
    mov edi, 4              ; Index = 4
    mov edx, [ebp + edi*4]  ; edx = array[4] = 5
    
    ; Example 3: Base + Displacement only
    ; mov ecx, [esp + 8]
    ; Common in function prologues
    push eax
    push ebx
    mov ecx, [esp + 4]      ; Get the value below top of stack
    
    ; Example 4: Index * Scale + Displacement (no base)
    ; mov eax, [esi*4 + matrix]
    ; Accessing static array with index only
    mov esi, 3              ; Row index
    mov eax, [esi*4 + matrix]  ; eax = matrix[3]
    
    ; Example 5: Complex SIB with all components
    ; 2D array access: matrix[row][col]
    ; For row-major order: base + (row*cols + col)*elementsize
    ; Let's say matrix is 4x4, so: [base + (row*4 + col)*4]
    mov ebx, matrix         ; Base address
    mov esi, 1              ; Row index = 1
    mov edi, 2              ; Column index = 2
    ; Calculate effective address: ebx + (esi*16) + (edi*4)
    ; This becomes: ebx + esi*16 + edi*4
    ; Or: [ebx + esi*4*4 + edi*4] = [ebx + esi*16 + edi*4]
    mov eax, [ebx + esi*16 + edi*4]  ; Access matrix[1][2]
    
    ; Example 6: Using different scales
    ; byte array (scale=1), word array (scale=2), dword array (scale=4), qword array (scale=8)
    mov eax, [ebx + esi*1]  ; byte array
    mov ax, [ebx + esi*2]   ; word array  
    mov eax, [ebx + esi*4]  ; dword array
    ; For qword (x86-32 would use FPU or MMX/SSE, but scale 8 is valid)
    
    ; Example 7: ModR/M byte examples
    ; Direct register addressing
    mov eax, ebx            ; ModR/M: 11 011 000 = 0xD8 (mod=11, reg=ebx(011), r/m=eax(000))
    
    ; Register indirect
    mov eax, [ebx]          ; ModR/M: 00 011 000 = 0x18 (mod=00, reg=eax(000), r/m=ebx(011))
    
    ; Register indirect with displacement
    mov eax, [ebx + 8]      ; ModR/M: 01 011 000 = 0x58 (mod=01 for 8-bit disp)
    
    ret
