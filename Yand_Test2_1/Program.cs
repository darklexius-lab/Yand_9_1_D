using System.Linq.Expressions;


int[] terms = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);
string mode = Console.ReadLine();
int CaseCheck = 0;
int OutText=999;
if (mode == "freeze") 
{
    CaseCheck = 1;
}
if (mode == "heat")
{
    CaseCheck = 2;
}
if (mode == "auto") 
{
    CaseCheck = 3; 
}
if (mode == "fan") 
{
    CaseCheck = 4; 
}

switch (CaseCheck)
{
    case 1: 
        {
            OutText = Math.Min(terms[0], terms[1]);
            break; 
        }
    case 2: 
        {
            OutText = Math.Max(terms[0], terms[1]);
            break; 
        }
    case 3:
        {
            OutText = terms[1];
            break;
        }
    case 4: 
        {
            OutText = terms[0];
            break; 
        }
    default: 
        {
            break; 
        }
}
Console.WriteLine(OutText);