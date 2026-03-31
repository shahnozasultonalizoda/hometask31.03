//stepik array1

//task1
// int n = Convert.ToInt32(Console.ReadLine());
// int [] numbers = new int[n];

// for(int i=0; i<n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i=0; i<n; i++)
// {
//     System.Console.Write(numbers[i] + " ");
// }

//task2

// int n = Convert.ToInt32(Console.ReadLine());
// int [] numbers = new int[n];

// for(int i=0; i<n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }

// System.Console.WriteLine(numbers[0]);

//task3
// int n = Convert.ToInt32(Console.ReadLine());
// int [] numbers = new int[n];

// for(int i=0; i<n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }

// System.Console.WriteLine(numbers[n-1]);

//task4

// int n = Convert.ToInt32(Console.ReadLine());
// int [] numbers = new int[n];

// for(int i=0; i<n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i=0; i<n; i++)
// {
//     if (numbers[i] % 2 != 0)
//     {
//         System.Console.Write(i+ " ");
//     }
// }

//task5
// int sum = 0; 
// int n = Convert.ToInt32(Console.ReadLine());
// int [] numbers = new int[n];

// for(int i=0; i<n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i=0; i<n; i++)
// {
   
//    sum += numbers[i];
// }

// System.Console.WriteLine(sum);

//task6
// int n = Convert.ToInt32(Console.ReadLine());
// int [] numbers = new int[n];

// for(int i=0; i<n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i=0; i<n; i++)
// {
//     if(numbers[i] %2 == 0)
//     {
//         System.Console.Write(numbers[i] + " ");
//     }
// }

//task7

// int n = Convert.ToInt32(Console.ReadLine());
// int [] numbers = new int[n];

// for(int i=0; i<n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i=0; i<n; i++)
// {
//     if(numbers[i] % 2 != 0)
//     {
//         System.Console.Write(numbers[i] + " ");
//     }
// }

//task8
// int min = 999999;
// int n = Convert.ToInt32(Console.ReadLine());
// int [] numbers = new int[n];

// for(int i = 0 ; i<n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i=0; i<n; i++)
// {
//     if(numbers[i] < min)
//     min = numbers[i];
// }

// System.Console.WriteLine(min);
//task9

// int n = Convert.ToInt32(Console.ReadLine());
// int [] numbers = new int [n];
// for(int i=0; i<n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i=0; i<n; i++)
// {
//     if(numbers[i] > 0)
//     {
//         numbers[i] = 0;
//     }

//     System.Console.Write(numbers[i] + " ");
// }

//task10
// int n = Convert.ToInt32(Console.ReadLine());
// int [] numbers = new int[n];
// for(int i = 0; i<n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i=n-1; i>=0; i--)
// {
//     System.Console.Write(numbers[i] + " ");
    
// }

// Task11
// int max = -9999;
// int n = Convert.ToInt32(Console.ReadLine());
// int [] numbers = new int[n];

// for(int i=0; i<n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i=0; i<n; i++)
// {
//     if(numbers[i] > max)
//     max = numbers[i];
// }
// System.Console.WriteLine(max);

//task12
// int cnt =0;
// int n = Convert.ToInt32(Console.ReadLine());
// int [] numbers = new int[n];

// for(int i=0; i<n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i=0; i<n; i++)
// {
//     if(n == numbers[i])
//     cnt++;
// }

// System.Console.WriteLine(cnt);

//task13
// int z=1;
// int n = Convert.ToInt32(Console.ReadLine());
// int [] numbers = new int[n];

// for(int i=0; i<n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
//  z*=numbers[i];

// }

// for(int i=0; i< n-1; i++)
// {
//     System.Console.Write(numbers[i] + "*");
// }

// Console.WriteLine(numbers[n-1]+"=" + z);

//task14

// int n = Convert.ToInt32(Console.ReadLine());

// int[] numbers = new int[n];

// for (int i = 0; i < n; i++)
// {
//     numbers[i] = Convert.ToInt32(Console.ReadLine());
// }

// string res = "NO";

// for (int i = 1; i < n; i++)
// {
//     if ((numbers[i] > 0 && numbers[i - 1] > 0) || 
//         (numbers[i] < 0 && numbers[i - 1] < 0))
//     {
//         res = "YES";
//         break;
//     }
// }

// Console.WriteLine(res);


//array 2
// int n = Convert.ToInt32(Console.ReadLine());
// int count =0;
// int [] num = new int[n];
// for(int i=0; i<n; i++)
// {
//     num[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i=1; i<n; i++)
// {
//     if(num[i-1] < num[i])
//     {
//         count++;
//     }
// }
// System.Console.WriteLine(count);

//task2

// int n = Convert.ToInt32(Console.ReadLine());
// int count =0;
// int [] num = new int[n];
// for(int i=0; i<n; i++)
// {
//     num[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i=1; i<n; i++)
// {
//     if(num[i-1] < num[i] && num[i+1] < num[i] )
//     {
//         count++;
//     }
// }
// System.Console.WriteLine(count);

//array



