%{
	#include "y.tab.h"
	int yywrap(void);
%}
%%
a { return A;};
b { return B;};
\n { return EOL;};
. { printf("Invalid string\n");}
[ \t]+  ;
%%

int yywrap(){
	return 1;
}
