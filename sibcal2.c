#include <stdio.h>
#include <stdlib.h>
#include <string.h>

// === Helpers for SIB encoding ===
int encodeScale(int scale) {
    switch (scale) {
        case 1: return 0b00;
        case 2: return 0b01;
        case 4: return 0b10;
        case 8: return 0b11;
        default: return -1;
    }
}

int encodeRegister(const char *reg) {
    if (!strcmp(reg, "eax")) return 0b000;
    if (!strcmp(reg, "ecx")) return 0b001;
    if (!strcmp(reg, "edx")) return 0b010;
    if (!strcmp(reg, "ebx")) return 0b011;
    if (!strcmp(reg, "esp")) return 0b100; // special index
    if (!strcmp(reg, "ebp")) return 0b101;
    if (!strcmp(reg, "esi")) return 0b110;
    if (!strcmp(reg, "edi")) return 0b111;
    return -1;
}

// === Manual SIB calculation ===
void calculateSIB() {
    int scale;
    char arr[50], index[10], base[10];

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

    if (s == -1 || i == -1 || b == -1) {
        printf("Invalid input!\n");
        return;
    }

    int sib = (s << 6) | (i << 3) | b;

    printf("\n--- SIB Result ---\n");
    printf("Array: %s\n", arr);
    printf("Scale bits: %02b\n", s);
    printf("Index bits: %03b\n", i);
    printf("Base  bits: %03b\n", b);
    printf("SIB byte: %08b (0x%02X)\n", sib, sib);
}

// === Print section from file ===
void printSection(const char *filename, const char *section) {
    FILE *fp = fopen(filename, "r");
    if (!fp) { 
        perror("file"); 
        exit(1); 
    }

    char line[256];
    int print = 0;

    while (fgets(line, sizeof(line), fp)) {
        if (strstr(line, "section .data"))  print = !strcmp(section, "data");
        else if (strstr(line, "section .bss"))   print = !strcmp(section, "bss");
        else if (strstr(line, "section .text"))  print = !strcmp(section, "text");
        else if (print) printf("%s", line);
    }
    fclose(fp);

    // Notes for sections
    if (!strcmp(section, "data")) {
        printf("\n[NOTE] Choose array & scale:\n db→1, dw→2, dd→4, dq→8\n");
    } else if (!strcmp(section, "bss")) {
        printf("\n[NOTE] This section is useless for SIB\n");
    } else if (!strcmp(section, "text")) {
        printf("\n[NOTE] Base register ~ esi/edi, Index register ~ ecx\n");
    }
}

int main() {
    int choice;
    do {
        printf("\n--- MENU ---\n");
        printf("1. View .data section\n");
        printf("2. View .bss section\n");
        printf("3. View .text section\n");
        printf("4. Calculate SIB\n");
        printf("5. Exit\n");
        printf("Choice: ");
        scanf("%d", &choice);

        switch (choice) {
            case 1: printSection("test_03.asm", "data"); break;
            case 2: printSection("test_03.asm", "bss"); break;
            case 3: printSection("test_03.asm", "text"); break;
            case 4: calculateSIB(); break;
            case 5: printf("Bye!\n"); break;
            default: printf("Invalid!\n");
        }
    } while (choice != 5);
    return 0;
}
