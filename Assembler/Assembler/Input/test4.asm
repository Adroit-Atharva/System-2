section .text
	global main

main:
	push eax
      xor eax,eax
      sub eax,ebx
      or edx,esi
      inc edx
      dec edi
      pop esi
      mov eax,0x12345678
      add eax,47
      sub edi,56
