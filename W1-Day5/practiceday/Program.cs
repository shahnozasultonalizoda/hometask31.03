//task1

//  int FindMid(int a, int b, int c)
// {
//     if ((a >= b && a <= c) || (a <= b && a >= c))
//     return a;
//     else if((b>=a && b <=c) || (b<=a && b>=c))
//     return b;
//     else return c;
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(FindMid(a,b,c));

//task2


// String Nums (int a, int b)
// {
//     if((a > 0 && b>0) || (a<0 && b <0))
//     return "True";
//     else return "False";
// }

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());

// System.Console.WriteLine(Nums(a,b));

//task3

// int n = Convert.ToInt32(Console.ReadLine()); // 1234567
// int size = 0;

// for (int i = n; i > 0; i /= 10) // i = 0
// {
//     size++; // size = 7
// }

// int mid = size / 2; // 7 / 2 = 3

// for (int i = 1; i <= mid; i++)
// {
//     n /= 10; // 1234
// }

// System.Console.WriteLine(n % 10);

//task4

// bool IsPalindrome(string text , int start , int end)
// {
//     if(start >= end)
//     {
//         return true;
//     }
//     else if(text[start] != text[end])
//     {
//         return false;
//     }
//     return IsPalindrome(text , start+1 , end-1);
// }
// string text1 = "RADAR";
// bool result = IsPalindrome(text1 , 0 , text1.Length-1 );

// if (result)
// {
//     System.Console.WriteLine("Palindrom");
// }
// else
// {
//     System.Console.WriteLine("Nor palindrom");
// }

//task5
// int Sum(int a)
// {
//     if(a < 10)
//     {
//         return a;
//     }
//    else return Sum(a/10) + Sum(a%10);

// }
// System.Console.WriteLine(Sum(2));

//task7
// string Reverse(string text , int start , int end)
// {
//     if(text.Length == 0)
//     {

//     }
// }

// int Pow(int x , int y)
// {
//     if(y == 0 )
//     {
//         return 1;
//     }

//     else return x * Pow(x,y-1)  ;
// }

// System.Console.WriteLine(Pow(5,3));

//task6
// string Reverse(string text)
// {
//     if(text.Length == 1)
//     {
//         return text;
//     }

//     else return Reverse(text.Substring(1)) + text[0];
// }
// string text1 = "Hello";
// System.Console.WriteLine(Reverse(text1));

//task8

// int Fibonacci(int a)
// {
//     if (a == 0 || a == 1)
//     {
//         return a;
//     }

//     else return Fibonacci(a - 2) + Fibonacci(a - 1);
// }

// int n = Convert.ToInt32(Console.ReadLine());
// for (int i = 0; i < n; i++)
// {
//     System.Console.WriteLine(Fibonacci(i));
// }













