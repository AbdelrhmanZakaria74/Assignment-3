using System.ComponentModel.Design;
using System.Data.Common;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            //Console.WriteLine("please enter number");
            //int.TryParse(Console.ReadLine(), out int number);
            //if (number % 3 == 0 && number % 4 == 0)
            //{
            //    Console.WriteLine("yes");
            //}
            //else
            //{
            //    Console.WriteLine("no");
            //}

            #endregion
            #region 2
            //Console.WriteLine("please enter number");
            //int number;
            //int.TryParse(Console.ReadLine(),out number);
            //if (number < 0)
            //{
            //    Console.WriteLine("negative");
            //}
            //else if (number > 0)
            //{
            //    Console.WriteLine("positive");
            //}
            //else
            //{
            //    Console.WriteLine("no negative , no positive");
            //}

            #endregion
            #region 3 
            //Console.WriteLine("please enter num1,num2,num3");
            //int.TryParse(Console.ReadLine(), out int num1);
            //int.TryParse(Console.ReadLine(), out int num2);
            //int.TryParse(Console.ReadLine(), out int num3);
            //int[] numbers = {num1, num2, num3};
            //Console.WriteLine($"max element = {numbers.Max()}");
            //Console.WriteLine($"min element = {numbers.Min()}");
            #endregion
            #region 4
            //Console.WriteLine("enter the number");
            //int.TryParse(Console.ReadLine(), out int number);
            //if (number % 2 == 0)
            //{
            //    Console.WriteLine($"{number} is even");
            //}
            //else
            //{
            //    Console.WriteLine($"{number} is odd");
            //}
            #endregion
            #region 5
            //Console.WriteLine("please enter letter");
            // char.TryParse(Console.ReadLine(),out char letter);

            //if (letter == 'a'|| letter == 'e' || letter == 'i' || letter == 'o' || letter == 'u')
            //{
            //    Console.WriteLine("vowel");
            //}
            //else
            //{
            //    Console.WriteLine("consonant");
            //}
            #endregion
            #region 6
            //Console.WriteLine("please enter num ");
            //int.TryParse(Console.ReadLine(), out int num);
            //for (int i = 1; i <= num; i++)
            //{
            //    Console.Write(i);
            //}

            #endregion
            #region 7 
            //Console.WriteLine("please enter number");
            //int.TryParse(Console.ReadLine(), out int num);
            //int result = num;

            //for (int i = 1; i <= 12; i++)
            //{
            //    result = num * i;
            //    Console.WriteLine(result);
            //}
            #endregion
            #region 8
            //Console.WriteLine("enter num");
            //int.TryParse(Console.ReadLine(), out int num);
            //for(int i =1;i<=num;++i)
            //{
            //    if(i %2 ==0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            #endregion
            #region 9
            //Console.WriteLine("enter num1");
            //double.TryParse(Console.ReadLine(), out double num1);
            //Console.WriteLine("enter num2");
            //double.TryParse(Console.ReadLine(), out double num2);
            //double result = 1;
            //for (int i = 1; i <= num2; i++)
            //{
            //    result *= num1;
            //}
            //Console.WriteLine($"result:{result}");
            #endregion
            #region 10
            //Console.WriteLine("enter number of subjects");
            //int.TryParse(Console.ReadLine(), out int subjects);
            //int[] marks = new int[subjects];
            //for (int i = 0; i < subjects; i++)
            //{
            //    Console.WriteLine("please enter mark of subject");
            //    marks[i] = int.Parse(Console.ReadLine());
            //}
            //int sum= marks.Sum();
            //Console.WriteLine($"total marks = {sum}");
            //Console.WriteLine($"average marks = {marks.Average()}");
            //Console.WriteLine($"percenage = {(sum/500.0)*100}");

            #endregion
            #region 11
            //Console.WriteLine("enter year");
            //int.TryParse(Console.ReadLine(), out int year);
            //Console.WriteLine("enter month");
            //int.TryParse(Console.ReadLine(), out int month);
            //int days = DateTime.DaysInMonth(year, month);
            //Console.WriteLine($"days of month {days}");
            #endregion
            #region 12
            //Console.WriteLine("enter num1");
            //int.TryParse(Console.ReadLine(), out int num1);
            //Console.WriteLine("enter operand");
            //char operand =char.Parse(Console.ReadLine());

            //    Console.WriteLine("enter num2");
            //    int.TryParse(Console.ReadLine(), out int num2);
            //     int result;
            //    switch (operand)
            //    {
            //        case '+':
            //            int sum = num1 + num2;
            //            Console.WriteLine($" {num1} {operand} {num2} = {sum} ");
            //            break;
            //        case '-':
            //        int sub = num1 - num2;
            //        Console.WriteLine($" {num1} {operand} {num2} = {sub} ");
            //        break;
            //        case '*':
            //        int mul = num1 * num2;
            //        Console.WriteLine($" {num1} {operand} {num2} = {mul} ");
            //        break;
            //        case '/':
            //        int div = num1 / num2;
            //        Console.WriteLine($" {num1} {operand} {num2} = {div} ");
            //        break;
            //        default:
            //            Console.WriteLine("invaild operation ");
            //            break;
            //    }

            #endregion
            #region 13
            //Console.WriteLine("enter string");
            //string value = Console.ReadLine();
            //string reversed = " ";
            //for (int i = value.Length - 1; i >= 0; i--)
            //{
            //    reversed += value[i];
            //}
            //Console.WriteLine(reversed);
            #endregion
            #region 14
            //Console.WriteLine("enter int");
            //string value = Console.ReadLine();
            //string reversed = " ";
            //for (int i = value.Length - 1; i >= 0; i--)
            //{
            //    reversed += value[i];
            //}
            //Console.WriteLine(reversed);

            #endregion
            #region 15
            //Console.WriteLine("please enter start range");
            //int.TryParse(Console.ReadLine(), out int start);
            //Console.WriteLine("please enter end range");
            //int.TryParse(Console.ReadLine(), out int end);

            //Console.WriteLine($"The prime number between {start} and {end} are:");
            //for (int num = start; num <= end; num++)
            //{
            //    bool isprime = true;
            //    if (num <= 1)
            //    {
            //        isprime = false;
            //    }
            //    else
            //    {
            //        for (int i = 2; i <= Math.Sqrt(num); i++)
            //        {
            //            if (num % i == 0)
            //            {
            //                isprime = false;
            //                break;
            //            }
            //        }
            //    }
            //    if (isprime)
            //        Console.Write(num + " ");

            //}
            #endregion
            #region 16
            //Console.WriteLine("enter number");
            //int.TryParse(Console.ReadLine(),out int num);
            //string binary = "";
            //while (num > 0)
            //{
            //    int remainder = num % 2;
            //    binary = remainder + binary; //so remainder will be  in first
            //    num /= 2;
            //}
            //Console.WriteLine($"The Binary of {num} is { binary}");

            #endregion
            #region 17
            //Console.Write("Enter x1: ");
            //double x1 = double.Parse(Console.ReadLine());
            //Console.Write("Enter y1: ");
            //double y1 = double.Parse(Console.ReadLine());

            //Console.Write("Enter x2: ");
            //double x2 = double.Parse(Console.ReadLine());
            //Console.Write("Enter y2: ");
            //double y2 = double.Parse(Console.ReadLine());

            //Console.Write("Enter x3: ");
            //double x3 = double.Parse(Console.ReadLine());
            //Console.Write("Enter y3: ");
            //double y3 = double.Parse(Console.ReadLine());


            //double area = x1 * (y2 - y3) +
            //              x2 * (y3 - y1) +
            //              x3 * (y1 - y2);

            //if (area == 0)
            //    Console.WriteLine("The points lie on a single straight line.");
            //else
            //    Console.WriteLine("The points do NOT lie on a single straight line");


            #endregion
            #region 18
            //Console.WriteLine("Enter time taken by worker (in hours):  ");
            //double hours = double.Parse(Console.ReadLine());
            //if (hours >= 2 && hours <= 3)
            //{
            //    Console.WriteLine("highly efficient");
            //}
            //else if (hours >= 3 && hours <= 4)
            //{
            //    Console.WriteLine("increase their speed.");
            //}
            //else if (hours >= 4 && hours <= 5)
            //{
            //    Console.WriteLine("training to enhance their speed");

            //}
            //else if (hours > 5)
            //{ 
            //Console.WriteLine("leave the company");
            //}
            //else
            //{
            //    Console.WriteLine("invaild");
            //}

            #endregion
            #region 19
            //Console.Write("enter size of matrix : ");
            //int.TryParse(Console.ReadLine(), out int num);
            //for (int i = 0; i < num; i++)
            //{
            //    for (int j = 0; j < num; j++)
            //    {
            //        if (i == j)
            //            Console.Write("1");
            //        else
            //            Console.Write("0");
            //        Console.Write(" ");

            //    }
            //    Console.WriteLine();
            //}

            #endregion
            #region 20
            //Console.WriteLine("enter size of array");
            //int.TryParse(Console.ReadLine(), out int size);
            //Console.WriteLine("enter elements of arrays");
            //int[] element = new int[size];
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    element[i] = int.Parse(Console.ReadLine());
            //}
            //Console.WriteLine($"sum of all elements of the array : {element.Sum()}");
            #endregion
            #region 21
            //Console.WriteLine("enter size of arrays");
            //int.TryParse(Console.ReadLine(), out int size);
            //Console.WriteLine("enter elements of array1");
            //int[] arr1 = new int[size];
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    arr1[i] = int.Parse(Console.ReadLine());
            //}
            //Console.WriteLine("____________________");

            //Console.WriteLine("enter elements of array2");
            //int[] arr2 = new int[size];
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    arr2[i] = int.Parse(Console.ReadLine());
            //}
            //int [] merge_array = new int[size *2];
            //for (int i = 0;i < size;i++)
            //{
            //    merge_array[i] = arr1[i];
            //}
            //for (int i = 0; i < size; i++)
            //{
            //    merge_array[size +i] = arr2[i];
            //}
            //Array.Sort(merge_array);
            //Console.WriteLine("two array sorted in ascending order :");
            //Console.WriteLine(string.Join(" ", merge_array));
            #endregion
            #region 22
            //Console.WriteLine("enter size array");
            //int.TryParse(Console.ReadLine(), out int size);
            //Console.WriteLine("enter elements of array1");
            //int[] arr = new int[size];
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //}
            //bool[] vasited = new bool[size];
            //Console.WriteLine("freqency of each element");
            //for (int i = 0; i < size; i++)

            //{
            //    if (vasited[i] == true)
            //    {
            //        continue;
            //    }
            //    int count = 1;
            //    for (int j = i + 1; j < size; j++)
            //    {
            //        if (arr[i] == arr[j])
            //        {
            //            count++;
            //            vasited[j] = true;
            //        }
            //    }
            //    Console.WriteLine($"{arr[i]} occurs {count} times");
            //    }


            #endregion
            #region 23
            //Console.WriteLine("enter size array");
            //int.TryParse(Console.ReadLine(), out int size);
            //Console.WriteLine("enter elements of array1");
            //int[] arr = new int[size];
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //}
            //Console.WriteLine($"max of array : {arr.Max()}");
            //Console.WriteLine($"min of array : {arr.Min()}");
            #endregion
            #region 24
            //Console.WriteLine("enter size array");
            //int.TryParse(Console.ReadLine(), out int size);
            //Console.WriteLine("enter elements of array1");
            //int[] arr = new int[size];
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //}
            //    Array.Sort(arr);
            //Console.Write("the second largest element in an array ");
            //Console.WriteLine(string.Join(" ", arr[size-2]));
            #endregion
            #region 25
            //Console.Write("Enter size of array: ");
            //int n = int.Parse(Console.ReadLine());

            //int[] arr = new int[n];
            //Console.WriteLine("Enter array elements:");
            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //}
            //int maxDistance = -1;
            //int valueWithMaxDist = -1;

            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = i + 1; j < n; j++)
            //    {
            //        if (arr[i] == arr[j])
            //        {
            //            int distance = j - i - 1; 
            //            if (distance > maxDistance)
            //            {
            //                maxDistance = distance;
            //                valueWithMaxDist = arr[i];
            //            }
            //        }
            //    }
            //}

            //if (maxDistance >= 0)
            //{
            //    Console.WriteLine($"The longest distance is {maxDistance} cells, between two '{valueWithMaxDist}' values.");
            //}
            //else
            //{
            //    Console.WriteLine("No repeating elements found.");
            //}
            #endregion
            #region 26
            //Console.Write("Enter a sentence: ");
            //string input = Console.ReadLine();

            //string[] words = input.Split(' ');

            //for (int i = words.Length - 1; i >= 0; i--)
            //{
            //    Console.Write(words[i]);
            //    if (i > 0) Console.Write(" "); 
            //}
            //Console.WriteLine();
            #endregion
            #region 27
            //Console.Write("Enter size of array: ");
            //int size = int.Parse(Console.ReadLine());

            //int[] arr = new int[size];
            //Console.WriteLine("Enter array elements:");
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
               
            //}
            //for(int i = size-1;i >= 0;i--)
            //{
            //    int reversrd=arr[i];
            //    Console.Write(reversrd + " ");
            //}
              
            
            #endregion




        }
    }
}
