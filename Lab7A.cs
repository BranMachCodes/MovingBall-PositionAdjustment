using System;

namespace Lab7A
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the size of the array: ");
            int iterations = Convert.ToInt32(Console.ReadLine());
            
            int[] array = new int[iterations]; 
            
            //string[] cars = new string[4];


            for (int i = 0; i < array.Length; i++)
            {
                
               int num = i*i;
                Console.Write("|"+ num);
            }


        }
    }
}
