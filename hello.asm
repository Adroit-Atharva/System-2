section .data
	name dw "hello world",0,10

section .text
	extern printf
	global main

main:
	push name
	call printf
	add esp,4
	ret
