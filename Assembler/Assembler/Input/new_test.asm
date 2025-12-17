section .data
num1 dd 10
num2 dd 305419896
msg  db "HELLO"

section .text

; ---------- MOV tests ----------

mov eax, ebx
mov ecx, edx
mov esi, edi

mov eax, 10
mov ebx, 127
mov ecx, 128
mov edx, 305419896

mov eax, [ebx+ecx*4]
mov esi, [eax+edx*2]
mov [esi+edi*8], eax
mov [ebx+esi*4], edx

; ---------- ADD tests ----------

add eax, ebx
add ecx, 10
add edx, 127
add esi, 128

add eax, [ebx+ecx*4]
add [eax+esi*2], ebx

; ---------- SUB tests ----------

sub eax, ebx
sub ecx, 10
sub edx, 200

sub eax, [ebx+ecx*4]
sub [esi+edi*8], eax

; ---------- CMP tests ----------

cmp eax, ebx
cmp ecx, 10
cmp edx, 300

cmp eax, [ebx+ecx*4]
cmp [eax+esi*2], ebx

; ---------- OR tests ----------

or eax, ebx
or ecx, 10

or eax, [ebx+ecx*4]
or [esi+edi*8], eax

; ---------- ADC tests ----------

adc eax, ebx
adc ecx, 10

adc eax, [eax+edx*2]
adc [ebx+esi*4], ecx

; ---------- SBB tests ----------

sbb eax, ebx
sbb ecx, 10

sbb eax, [ebx+ecx*4]
sbb [esi+edi*8], eax

; ---------- XOR tests ----------

xor eax, ebx
xor ecx, 10

xor eax, [ebx+ecx*4]
xor [eax+esi*2], ebx

; ---------- INC / DEC ----------

inc eax
inc ebx
inc esi

dec ecx
dec edx
dec edi

