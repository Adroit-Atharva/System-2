%{
#include <stdio.h>
%}

%%
#[0-9]+          { printf("NUMBER: %s\n", yytext); } 
[a-zA-Z_][a-zA-Z0-9_]*   { printf("IDENTIFIER: %s\n", yytext); }
[ \t\n]+        ;   /* ignore whitespace */
.               { printf("UNKNOWN: %s\n", yytext); }
[333]*		{ printf("three 3's :%s\n",yytext); }
%%

int main(void) {
    yylex();
    return 0;
}

