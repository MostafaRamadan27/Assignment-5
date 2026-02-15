using Assignment_5.Enum;

namespace Assignment_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region EX01 Enum 
            //Console.WriteLine("Enter Day Number ( 0 - 6)");
            //int.TryParse(Console.ReadLine() , out int num);
            //int day = num;
            //Week dayNumber = (Week)day;
            //Console.WriteLine(dayNumber);
            //switch (dayNumber)
            //{

            //    case Week.Sunday:
            //    case Week.Monday:
            //    case Week.Tuesday:
            //    case Week.Wednesday:
            //    case Week.Thursday:
            //        Console.WriteLine("Today is Workday");
            //        break;

            //    case Week.Friday:
            //    case Week.Saturday:
            //        Console.WriteLine("Today is Weekend");
            //        break;
            //}
            #endregion

            #region P02 Arrays
            #region Q1
            //Console.WriteLine("Enter the number of elements in the array:");
            //int Number;
            //int.TryParse(Console.ReadLine(), out Number);
            //int [] Numbers = new int[Number];
            //int maxNumber = 0;
            //int minNumber = 0;
            //int sum = 0;
            //float avg ;
            //for (int i = 0; i < Numbers.Length; i++)
            //{
            //    Console.Write($" Enter Element [{i}] : ");
            //    int.TryParse(Console.ReadLine(), out int num);
            //    Numbers[i] = num;

            //}
            //Console.Clear();
            //Console.Write("Array : [");
            //for (int i = 0; i < Numbers.Length; i++)
            //{
            //    Console.Write($" {Numbers[i]} ,");

            //}
            //Console.WriteLine("]");
            // maxNumber = Numbers[0];
            //minNumber = Numbers[0];
            //sum = Numbers[0];
            //for (int i = 1; i < Numbers.Length; i++)
            //{
            //    if (maxNumber < Numbers[i])
            //    {
            //        maxNumber = Numbers[i];
            //    }
            //    if (minNumber > Numbers[i])
            //    {
            //        minNumber = Numbers[i];
            //    }

            //    sum += Numbers[i];
            //    //avg = sum / Numbers.Length;

            //}
            //        Console.WriteLine($"maxNumber = : {maxNumber}");
            //        Console.WriteLine($"minNumber = : {minNumber}");
            //        Console.WriteLine($"Sum = : {sum}");
            //        Console.WriteLine($"Avg = : {avg = (float)sum / Numbers.Length }");
            //int[] reversearray; 
            //    Console.Write($"Reverse Array =>   ");
            //for (int i = Numbers.Length - 1 ; i >= 0; i--)
            //{
            //    Console.Write($" {Numbers[i]}, ");
            //} 
            #endregion

            #region Q2
            //int[,] studentMarks = {{ 70, 60, 80, 90 } ,{95,85,80,55 } , {99,88,75,89} };
            //float avg = 0;
            //int totalDegree = 0;
            //for (int row = 0; row < studentMarks.GetLength(0); row++)
            //{
            //        int sum = 0;
            //    Console.WriteLine($"Student{row + 1} ");
            //    for (int column = 0; column < studentMarks.GetLength(1); column++)
            //    {
            //        Console.Write($"Subject {column + 1} : {studentMarks[row , column]} ");
            //        Console.WriteLine();
            //        sum += studentMarks[row, column];
            //        //Console.WriteLine(sum);
            //    }
            //        totalDegree += sum;
            //    avg = (float)sum / studentMarks.GetLength(1);
            //    Console.WriteLine($"Avg Marks of Students  = {avg}");
            //    Console.WriteLine();
            //}
            //Console.WriteLine($"Total Class Degree =  {totalDegree}");
            #endregion
            #endregion

            #region P03
            #region Q1
            //Console.WriteLine("Enter First Number");
            //int Number1 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter Second Number");
            //int Number2 = int.Parse(Console.ReadLine());
            //BasicCalculator(Number1, Number2, out int Add, out int Subtract, out int Multiply, out float Divide);
            //Console.WriteLine($"Add Number = {Add}");
            //Console.WriteLine($"Subtract Number = {Subtract}");
            //Console.WriteLine($"Multiply Number = {Multiply}");
            //Console.WriteLine($"Divide Number = {Divide}"; 
            #endregion
            #region Q2
            //Console.WriteLine("Enter Circle Radius");
            //double radius = double.Parse(Console.ReadLine());
            //CalculateCircle(radius, out double area, out double circumference);
            #endregion
            #endregion
        }
        #region P03

        #region Q1
        //static void BasicCalculator(int Number1, int Number2, out int Add, out int Subtract, out int Multiply, out float Divide)
        //{
        //    Add = Number1 + Number2;
        //    Subtract = Number1 - Number2;
        //    Multiply = Number1 * Number2;
        //    if (Number2 != 0)
        //    {
        //        Divide = (float)Number1 / Number2;
        //    }
        //    else
        //    {
        //        Divide = 0;
        //    }
        //} 
        #endregion
        #region Q2
        //static void CalculateCircle(double radius , out double area, out double circumference) 
        //{
        
        //    area = Math.PI * radius * radius;
        //    Console.WriteLine($"Area = {area}");
        //    circumference = 2 * Math.PI * radius;
        //    Console.WriteLine($"circumference = {circumference}");

        //}
        #endregion
        #endregion
    }
}
