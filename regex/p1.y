%{
	#include<stdio.h>
	#include<stdlib.h>
	int yyerror(const char *){};
	int yylex();
%}

%token A B EOL

%%
input: |  input string; 

string: 
      S EOL { printf("Accepted\n"); }
     | EOL { printf("Empty string is not accpeted\n"); }
	| error EOL { printf("Not Accepted\n"); } 
    ; 
S: A T B;
T: | T A | T B  ;
	    

%%

int main(){
	printf("Enter String (a or b) : \n");
	yyparse();
	return 0;
}
