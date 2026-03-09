//task1
//int Fact(int n)
//{
//    if(n<=1)
//    {
//        return 1;
//    }
//    else
//    {
//        return n * Fact(n-1);
//    }
//}
//
//Console.WriteLine(Fact(5));

//task2
//int Sum(int n)
//{
//    if( n <= 1)
//    {
//        return n;
//    }
//    else
//    {
//    return Sum(n-1) + Sum(n-2);
//    }
//    
//}
//System.Console.WriteLine(Sum(6));


//task3
//int Fact(int n)
//{
//    if(n<=1)
//    {
//        return n;
//    }
//    else
//    {
//        return n * Fact(n-2);
//    }
//}
//Console.WriteLine(Fact(9));


////////////home task--------------------------------------

//task1
//void Sum(int n)
//{
//    if(n==0)
//    {
//        return;
//    }
//
//    Sum(n-1);
//    Console.WriteLine(n);
//
//}
//Sum(10);


//task2
//void Sum(int n)
//{
//    if(n==0)
//    {
//        return;
//    }
//
// Console.WriteLine(n);
//    Sum(n-1);
//   
//
//}
//Sum(10);


//task3
//int Fact(int n)
//{
//    if(n<=1)
//    {
//        return 1;
//    }
//    else
//    {
//        return n + Fact(n-1);
//    }
//}
//
//Console.WriteLine(Fact(10));

//task4
//  void Fact(int n)
//{
//   if(n == 0)
//   {
//       return;
//   }
// 
//      
//   Fact(n/10);
//   Console.Write(n%10 + " ");
//}
//int  n=Convert.ToInt32(Console.ReadLine());
// Fact(n);


//task5
// int  cnt = 0;
// void Count(int n)
// {
//     if (n <= 0)
//     {
//         return;
//     }
//     Count(n / 10);
//     cnt ++;
// }
// int n = Convert.ToInt32(Console.ReadLine());
// Count(n);
// Console.WriteLine(cnt);


//tas6
// void Even(int a, int b)
//{
//    
//    if(a>b)
//    {
//        return;
//    }
//    if(a%2==0)
//    {
//      System.Console.WriteLine(a + " ");  
//    }
//
//   Even(a+1,b);
//
//}
// void Odd(int a, int b)
//{
//    
//    if(a>b)
//    {
//        return;
//    }
//    if(a%2!=0)
//    {
//      System.Console.WriteLine(a + " ");  
//    }
//
//   Odd(a+1,b);
//
//}
//
//int a = 1;
//int b = 10;
//  Console.WriteLine("All even numbers from 1 to 20 are :");
//        Even(a, b);
//
//        Console.WriteLine();
//
//        Console.WriteLine("All odd numbers from 1 to 20 are :");
//        Odd(a, b );;
//
//
//