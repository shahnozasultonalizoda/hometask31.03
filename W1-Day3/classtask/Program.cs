//Function3 - stepik
//task1

// int FindMinimum(int a, int b, int c, int d)
// {
//     int min = a;
//     if(b < min) min = b;
//     if(c< min) min = c;
//     if(d < min) min = d;

//     return min;

// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());
// int d = Convert.ToInt32(Console.ReadLine());

// System.Console.WriteLine(FindMinimum(a,b,c,d));

//task2

// float AverageOfNumbers(float a, float b, float c, float d)
// {
//     return (a+b+c+d)/4;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());
// int d = Convert.ToInt32(Console.ReadLine());

// System.Console.WriteLine(AverageOfNumbers(a,b,c,d));

//task3

// double FindPerimeter(char figure, double num)
// {
//     if(figure == 's')
//     {
//         return num*4;
//     }

//     else if(figure == 'c')
//     {
//         return num * 3.14 *2;
//     }
//     else
//     {
//         return 0;
//     }
// }

// char figure = Convert.ToChar(Console.ReadLine());
// double num = Convert.ToDouble(Console.ReadLine());

// System.Console.WriteLine(FindPerimeter(figure , num));

//task4
// int ConvertToSeconds(int a)
// {
//     return a*60;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(ConvertToSeconds(a));
//task5

//  char CheckGrade(int grade)
// {
//     if(grade <=100 && grade >= 90)
//     {
//         return 'A';
//     }

//     else if(grade <=89 && grade >= 80)
//     {
//         return 'B';
//     }

//     else if(grade <=79 && grade >= 70)
//     {
//         return 'C';
//     }

//     else if(grade <=69 && grade >= 60)
//     {
//         return 'D';
//     }

//     else 
//     {
//         return 'F';
//     }
// }

// int grade = Convert.ToInt32(Console.ReadLine());

// System.Console.WriteLine(CheckGrade(grade));

//task5
using System.Runtime.CompilerServices;

// string IsPalindrome(int n)
// {
//     int a1 = n/1000%10;
//     int a2 = n/100%10;
//     int a3 = n/10%10;
//     int a4 = n%10;

//     if((a1==a4) && (a2 == a3))
//     {
//         return "Yes";
//     }

//     else return "No";
// }

// int a = Convert.ToInt32(Console.ReadLine());

// System.Console.WriteLine(IsPalindrome(a));

// int SumOfDigits(int n)
// {
//     int a1 = n/1000%10;
//     int a2 = n/100%10;
//     int a3 = n/10%10;
//     int a4 = n%10;

//     return a1+a2+a3+a4;
// }
// int a = Convert.ToInt32(Console.ReadLine());

// System.Console.WriteLine(SumOfDigits(a));
//
// int SumOfDigits(int n)
// {
    
//     int a1 = n/100%10;
//     int a2 = n/10%10;
//     int a3 = n%10;

//     return a1+a2+a3;
// }
// int a = Convert.ToInt32(Console.ReadLine());

// System.Console.WriteLine(SumOfDigits(a));
//
// int GetRemainder(int a, int b)
// {
//     return (a%b) - (a/b);
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());

// System.Console.WriteLine(GetRemainder(a,b));


//
// int  GetCube(int a)
// {
//     return (a*a*a)/(a*a);
// }

// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(GetCube(a));




