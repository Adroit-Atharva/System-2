%{
#include "calc.tab.h"   /* Include tokens from Yacc */
%}

%%
[0-9]+      { yylval = atoi(yytext); return NUMBER; }
[+\-*/()]   { return yytext[0]; }
[ \t\n]+    ;   /* Ignore whitespace */
.           { return yytext[0]; }
%%

