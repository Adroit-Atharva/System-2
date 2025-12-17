// we want the following from this piece of code for test_03.asm file:-
// Binary: 10001110
// Hex: 0x8E

// the BIGGEST issue is to break it down to find three important pieces from the memory operand:
//  the base register, the index register, and the scale factor.

// approaches:-
// 1. can i store each label in an array, that would require n arrays if we have n labels
// the base would most probably be one of the index registers i.e esi or edi,
// and its instruction will be 'mov esi/edi, arr'
// so i just need to find a line that resembles mov reg, arr and store the reg in a var
// and compare that var with the predefined 3bit codes and assign the value accordingly to it

// i can create a dynamic array to check every line in the assmebly file
// after that i just need to check for 2 types of lines
// 1. arr/[anyname] db/dw/dd/dq [2,3,4,5,7] ;; this gives me scale
// 2. mov esi/edi, arr/[anyname] ;;this gives me the base
// 3. inc ecx/[any general purpose register inside loop] ;;using ecx as an iterator makes sense in assembly, mostly guess work and wishful thinking

// before that it would be better to divide the assembly code in three sections
// data section, bss section and text section
// this can be done by storing them in 3 dynamic arrays
// that way finding the declared arr and scale would be much easier
// after that find dd,dw,db,dq, i could create cases for all of it(to find the associated numbers)
//  and then search for their appearances
// in the text section that way finding the index would be easier too

// after that we have our SIB just need to calculate them in binary and hex and then display it
// scale can be determined in the data section. By checking how the array is declared(db - 1,dw - 2,dd - 4,dq - 8)
// determining index register is difficuly, although the register we are incrementing to iterate the array will most likely be the index general
// purpose register

// what if i made a menu driven program that shows the options to users to view the assembly file
// for themselves and then ask them to determine the scale with note db-1,dw-2,dd-4 and dq-8
// okay so it is better to ask the user to identify the registers by simply showing them the
// the assembly code and guiding thhem to it
//  then we can ask the user to note down the import contents needed to calculate the sib
//  using the entered information by the user we can calculate the sib
// as for the coding i just 2 functions to assign the values for scale and registers
//one function to calculate the sib and another to print the sections within the assembly code

#include <stdio.h>
#include <stdlib.h>
#include <string.h>

//function to return the corresponding 2bit scale values
int encodeScale(int scale){
    switch (scale){
    case 1:
        return 0b00;
    case 2:
        return 0b01;
    case 4:
        return 0b10;
    case 8:
        return 0b11;
    default:
        return -1;
    }
}

//function to return the corresponding 3 bit resgister values
int encodeRegister(const char *reg){
    if (!strcmp(reg, "eax"))
        return 0b000;
    if (!strcmp(reg, "ecx"))
        return 0b001;
    if (!strcmp(reg, "edx"))
        return 0b010;
    if (!strcmp(reg, "ebx"))
        return 0b011;
    if (!strcmp(reg, "esp"))
        return 0b100; // special index
    if (!strcmp(reg, "ebp"))
        return 0b101;
    if (!strcmp(reg, "esi"))
        return 0b110;
    if (!strcmp(reg, "edi"))
        return 0b111;
    return -1;
}

//cal SIB
void calculateSIB(){
    int scale; //to store the value of the scale 1,2,4,8
    char arr[50], index[10], base[10]; //to store arr, index and base registers

    printf("\nEnter scale (1,2,4,8): ");
    scanf("%d", &scale);
    printf("Enter array name: ");
    scanf("%s", arr);
    printf("Enter index register: ");
    scanf("%s", index);
    printf("Enter base register: ");
    scanf("%s", base);

    int s = encodeScale(scale);
    int i = encodeRegister(index);
    int b = encodeRegister(base);

    if (s == -1 || i == -1 || b == -1){
        printf("Invalid input!\n");
        return;
    }

    //shifting scale to 6-7 bits, index to 3-5bits and the rest is for the base i.e from 0-2
    int sib = (s << 6) | (i << 3) | b;

    printf("\n--- SIB Result ---\n");
    printf("Array: %s\n", arr);
    printf("Scale bits: %02b\n", s);
    printf("Index bits: %03b\n", i);
    printf("Base  bits: %03b\n", b);
    printf("SIB byte: %08b (0x%02X)\n", sib, sib);
}

// === Print section from file ===
void printSection(const char *filename, const char *section){
    FILE *fp = fopen(filename, "r");
    if (!fp){
        perror("file");
        exit(1);
    }

    char line[256]; // used to read one line at a time from the assembly code, should be dynamic array, just in case
    int print = 0;  // flag to check if we are in the section we are supposed to be in
    //print = 1 indicates we are inside the right section

     if (!strcmp(section, "data")){
        printf("\n[NOTE] Find the array you are dealing with and write down its scale and name:\n");
        printf("   db → scale 1\n");
        printf("   dw → scale 2\n");
        printf("   dd → scale 4\n");
        printf("   dq → scale 8\n\n");
    }else if (!strcmp(section, "bss")){
        printf("\n[NOTE]This section is useless, go back to text or data section to calculate SIB\n\n");
    }else if (!strcmp(section, "text")){
        printf("\n [NOTE]The register with the array you are dealing with is the base register, it is probably esi or edi\n");
        printf("\n [NOTE]The register your scale(number 1,2,4,8) is multiplying with is the index most probably ecx\n\n");
    }

    // fgets reads one line from the file at a time
    while (fgets(line, sizeof(line), fp)){
        // strstr function just searches the substring(in our case the sections) within the string
        // in our case the string is the line we read
        if (strstr(line, "section .data")){
            if (strcmp(section, "data") == 0)
                print = 1;
            else
                print = 0;
        }else if (strstr(line, "section .bss")){
            if (strcmp(section, "bss") == 0)
                print = 1;
            else
                print = 0;
        }else if (strstr(line, "section .text")){
            if (strcmp(section, "text") == 0)
                print = 1;
            else
                print = 0;
        }else if (print){
            printf("%s", line);
        }
    }
    fclose(fp);
}

int main(){
    int choice;
    do{
        printf("\n--- MENU ---\n");
        printf("1. View .data section\n");
        printf("2. View .bss section\n");
        printf("3. View .text section\n");
        printf("4. Calculate SIB\n");
        printf("5. Exit\n");
        printf("Choice: ");
        scanf("%d", &choice);

        switch (choice){
        case 1:
            printSection("test_03.asm", "data");
            break;
        case 2:
            printSection("test_03.asm", "bss");
            break;
        case 3:
            printSection("test_03.asm", "text");
            break;
        case 4:
            calculateSIB();
            break;
        case 5:
            printf("Bye!\n");
            break;
        default:
            printf("Invalid!\n");
        }
    } while (choice != 5);
    return 0;
}
