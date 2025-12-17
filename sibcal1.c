#include <stdio.h>
#include <stdlib.h>
#include <string.h>

// Dynamic array to hold lines
typedef struct {
    char **lines;
    int count;
} Section;

// Function to initialize a Section
void initSection(Section *sec) {
    sec->lines = NULL;
    sec->count = 0;
}

// Add a line to a Section
void addLine(Section *sec, const char *line) {
    sec->lines = realloc(sec->lines, (sec->count + 1) * sizeof(char*));
    sec->lines[sec->count] = strdup(line);
    sec->count++;
}

// Display a Section
void displaySection(Section *sec, const char *name) {
    printf("\n--- .%s section ---\n", name);

    // Extra note for .data section
    if (strcmp(name, "data") == 0) {
        printf("\n[NOTE] Find the array you are dealing with and write down its scale and name:\n");
        printf("   db → scale 1\n");
        printf("   dw → scale 2\n");
        printf("   dd → scale 4\n");
        printf("   dq → scale 8\n\n");
    }

     if (strcmp(name, "bss") == 0) {
        printf("\n[NOTE]This section is useless, go back to text or data section to calculate SIB\n\n");
    }

    if (strcmp(name, "text") == 0) {
        printf("\n [NOTE]The register with the array you are dealing with is the base register, it is probably esi or edi\n");
        printf("\n [NOTE]The register your scale(number 1,2,4,8) is multiplying with is the index most probably ecx\n\n");
    }

    for (int i = 0; i < sec->count; i++) {
        printf("%s\n", sec->lines[i]);
    }
}

// Free memory used by a Section
void freeSection(Section *sec) {
    for (int i = 0; i < sec->count; i++) {
        free(sec->lines[i]);
    }
    free(sec->lines);
}

// Parse file into 3 sections
void parseFile(const char *filename, Section *data, Section *bss, Section *text) {
    FILE *fp = fopen(filename, "r");
    if (!fp) {
        perror("Error opening file");
        exit(1);
    }

    char line[256];
    Section *current = NULL;

    while (fgets(line, sizeof(line), fp)) {
        // remove newline
        line[strcspn(line, "\n")] = 0;

        if (strstr(line, "section .data")) {
            current = data;
            continue;
        }
        if (strstr(line, "section .bss")) {
            current = bss;
            continue;
        }
        if (strstr(line, "section .text")) {
            current = text;
            continue;
        }

        if (current) addLine(current, line);
    }

    fclose(fp);
}

// === SIB Calculation Helpers ===

// Scale encoding
int encodeScale(int scale) {
    switch (scale) {
        case 1: return 0b00;
        case 2: return 0b01;
        case 4: return 0b10;
        case 8: return 0b11;
        default: return -1;
    }
}

// Register encoding (IA-32 encoding for SIB index/base)
int encodeRegister(const char *reg) {
    if (strcmp(reg, "eax") == 0) return 0b000;
    if (strcmp(reg, "ecx") == 0) return 0b001;
    if (strcmp(reg, "edx") == 0) return 0b010;
    if (strcmp(reg, "ebx") == 0) return 0b011;
    if (strcmp(reg, "esp") == 0) return 0b100; // special for index
    if (strcmp(reg, "ebp") == 0) return 0b101;
    if (strcmp(reg, "esi") == 0) return 0b110;
    if (strcmp(reg, "edi") == 0) return 0b111;
    return -1;
}

// Calculate and print SIB byte
void calculateSIB() {
    int scale;
    char arrName[50], indexReg[10], baseReg[10];

    printf("\nEnter scale factor (1,2,4,8): ");
    scanf("%d", &scale);
    printf("Enter array name: ");
    scanf("%s", arrName);
    printf("Enter index register (eax,ecx,edx,ebx,esi,edi): ");
    scanf("%s", indexReg);
    printf("Enter base register (eax,ecx,edx,ebx,esi,edi,ebp): ");
    scanf("%s", baseReg);

    int scaleBits = encodeScale(scale);
    int indexBits = encodeRegister(indexReg);
    int baseBits  = encodeRegister(baseReg);

    if (scaleBits == -1 || indexBits == -1 || baseBits == -1) {
        printf("Invalid input for scale/index/base!\n");
        return;
    }

    int sib = (scaleBits << 6) | (indexBits << 3) | baseBits;

    printf("\n--- SIB Calculation Result ---\n");
    printf("Array: %s\n", arrName);
    printf("Scale: %d → bits: %02b\n", scale, scaleBits);
    printf("Index: %s → bits: %03b\n", indexReg, indexBits);
    printf("Base : %s → bits: %03b\n", baseReg, baseBits);
    printf("SIB byte (binary): %08b\n", sib);
    printf("SIB byte (hex): 0x%02X\n", sib);
}

// === MAIN ===
int main() {
    Section data, bss, text;
    initSection(&data);
    initSection(&bss);
    initSection(&text);

    parseFile("test_03.asm", &data, &bss, &text);

    int choice;
    do {
        printf("\n--- MENU ---\n");
        printf("1. View .data section\n");
        printf("2. View .bss section\n");
        printf("3. View .text section\n");
        printf("4. Calculate SIB manually\n");
        printf("5. Exit\n");
        printf("Enter your choice: ");
        scanf("%d", &choice);

        switch (choice) {
            case 1: displaySection(&data, "data"); break;
            case 2: displaySection(&bss, "bss"); break;
            case 3: displaySection(&text, "text"); break;
            case 4: calculateSIB(); break;
            case 5: printf("Exiting...\n"); break;
            default: printf("Invalid choice! Try again.\n");
        }
    } while (choice != 5);

    freeSection(&data);
    freeSection(&bss);
    freeSection(&text);

    return 0;
}
