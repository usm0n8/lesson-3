// // 1
// int EvenCount(int n)
// {
//     int a = 0;
//     for(int i = n; i > 0; i /= 10)
//     {
//         if((i % 10) % 2 == 0) a++;
//     }
//     return a;
// }

// System.Console.WriteLine(EvenCount(12345));

// int OddCount(int n)
// {
//     int a = 0;
//     for(int i = n; i > 0; i /= 10)
//     {
//         if((i % 10) % 2 != 0) a++;
//     }
//     return a;
// }

// System.Console.WriteLine(OddCount(12345));

// int DigitCount(int n)
// {
//     int a = 0;
//     for(int i = n; i > 0; i /= 10)
//     {
//         a++;
//     }
//     return a;
// }

// System.Console.WriteLine(DigitCount(12345));

// int SumDigitCount(int n)
// {
//     int a = 0;
//     for(int i = n; i > 0; i /= 10)
//     {
//         a = a + i%10;
//     }
//     return a;
// }

// System.Console.WriteLine(SumDigitCount(12345));

// 2
// int Add(int a, int b)
// {
//     return a + b;
// }
// System.Console.WriteLine(Add(8, 4));

// int Subtract (int a, int b)
// {
//     return a - b;
// }
// System.Console.WriteLine(Subtract(8, 4));

// int Multiply (int a, int b)
// {
//     return a * b;
// }
// System.Console.WriteLine(Multiply(8, 4));

// int Division (int a, int b)
// {
//     return a / b;
// }
// System.Console.WriteLine(Division(8, 4));

// 3
// int MinDigit (int n)
// {
//     int a = 10;
//     for(int i = n; i > 0; i /= 10)
//     {
//         if(i % 10 < a) a = i%10;
//     }
//     return a;
// }

// int MaxDigit (int n)
// {
//     int a = 0;
//     for(int i = n; i > 0; i /= 10)
//     {
//         if(i % 10 > a) a = i%10;
//     }
//     return a;
// }

// System.Console.WriteLine(MinDigit(1234) + MaxDigit(1234));

// 4
// int Pow(int x, int y)
// {
//     int a = 1;
//     for(int i = 1; i <= y; i++)
//     {
//         a *= x; 
//     }
//     return a;
// }
// System.Console.WriteLine(Pow(2, 3));

// 5
// void Swap(ref int a, ref int b)
// {
//     int c = a;
//     a = b;
//     b = c;
// }
// int x = 5;
// int y = 10;
// Swap(ref x, ref y);
// System.Console.WriteLine($"x = {x}");
// System.Console.WriteLine($"y = {y}");

// 6
// void Divisors(int x)
// {
//     List<int> a = [];
//     for(int i = 1; i <= x; i++)
//     {
//         if(x % i == 0) Console.Write(i + " ");
//     }
// }
// Divisors(8);

// 7
// void IncrementArrayElements(int[] a, int b)
// {
//     for(int  i = 0; i < a.Length; i++)
//     {
//         a[i] = a[i] + b;
//     }
// }

// int[] arr = new int[]{1, 2, 3};
// int b = 5;

// IncrementArrayElements(arr, b);
// foreach (var item in arr)
// {
//     Console.Write(item + " ");
// }

// 8
// int MinNumber(int a, int b, int c, int d)
// {
//     var M1 = Math.Min(a, b);
//     var M2 = Math.Min(c, d);
//     var Min = Math.Min(M1, M2);
//     return Min;
// }

// System.Console.WriteLine(MinNumber(1, 2, 3, 4));

// 9
// int Min(int val1, int val2)
// {
//     return Math.Min(val1, val2);
// }
// System.Console.WriteLine(Min(1, 2));

// 10
// int Max(int val1, int val2)
// {
//     return Math.Max(val1, val2);
// }
// System.Console.WriteLine(Max(1, 2));
