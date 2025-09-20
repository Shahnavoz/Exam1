//TASK1
// int[] arr = new int[] { 1, 2, 3, 4 };
// int cnt = 0;
// for (int i = 0; i < arr.Length - 1; i++)
// {
//     if (arr[i] == arr[i + 1])
//     {
//         cnt++;
//     }
// }

// System.Console.WriteLine(cnt);

//TASK2
// int[] arr = new int[] { 1, 2, 3, 4 };
// int index = int.Parse(Console.ReadLine());

// for (int i = 0; i < arr.Length; i++)
// {
//     if (i == index) continue;
//     System.Console.Write(arr[i]+" ");
// }

//TASK3
// int n = int.Parse(Console.ReadLine());
// int[] arr = new int[n];
// int min = arr[0];
// int max = arr[0];

// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = int.Parse(Console.ReadLine());
// }

// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] < min)
//     {
//         min = i;
//     }
//     else if (arr[i] > max)
//     {
//         max = i;
//     }
// }
// int start = Math.Min(min, max);
// int end = Math.Max(min, max);


// for (int i = start; i <=end; i++)
// {
//     System.Console.Write(arr[i]+" ");
// }

//TASK4
// int n = int.Parse(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = int.Parse(Console.ReadLine());
// }

// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] > 0)
//     {
//         System.Console.Write(0 + " ");
//     }
//     else
//     {
//         System.Console.Write(arr[i]+" ");
//     }
// }

//TASK5
// int n = int.Parse(Console.ReadLine());
// int b = int.Parse(Console.ReadLine());
// int[] arr = new int[n];
// int cnt = 0;

// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = int.Parse(Console.ReadLine());
// }

// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] == b)
//     {
//         cnt++;
//     }
// }
// System.Console.WriteLine(cnt);

//TASK6
int n = int.Parse(Console.ReadLine());
   static void Fibonacci(int n)
    {
        if (n <= 0) return;   
        int a = 0;             
        int b = 1;             

        for (int i = 0; i < n; i++)
        {
            Console.Write(a + " ");
            int next = a + b;      
            a = b;                  
            b = next;
        }
    }

Fibonacci(n);

//TASK7
// int SumOfDigits(int n)
// {
//     int sum = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         sum += i % 10;
//     }
//     return sum;

// }
// int n = int.Parse(Console.ReadLine());

// System.Console.WriteLine(SumOfDigits(n));

//TASK8
// void Swap(ref int a, ref int b)
// {
//     int c;
//     c = a;
//     a = b;
//     b = c;
//     System.Console.WriteLine(a + " " + b);
// }
// int a = int.Parse(Console.ReadLine());
// int b= int.Parse(Console.ReadLine());
// Swap(ref a, ref b);

//TASK9
// void IncrementArrayElements(ref int[] arr, ref int n)
// {
//     for (int i = 0; i < arr.Length; i++)
//     {

//         System.Console.Write($"{arr[i] += n} ");
//     }
// }
// int[] arr = new int[] { 1, 2, 3, 4, 5 };
// int n = int.Parse(Console.ReadLine());

// IncrementArrayElements(ref arr, ref n);

//TASK10

// static void PrintEvenAndOdd(int a, int b)
// {
//     if (a > b) return;           
//     if (a % 2 == 0)
//         Console.Write(a+" ");
//     if (a % 2 != 0)
//         Console.Write(+a + " ");

//     PrintEvenAndOdd(a + 1, b);  
// }

// int a = int.Parse(Console.ReadLine());
// int b = int.Parse(Console.ReadLine());
// PrintEvenAndOdd(a, b);