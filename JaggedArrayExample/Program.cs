using System;

namespace JaggedArrayExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*A jagged array(also known as a ragged array) is an array of arrays in which the member
            arrays in turn can be of different dimensions and sizes
            
            Syntax: Datatype [ ][ ] arrayname = new Datatype [rows][ ];

            int[][] jagged = new int[3][];

            jagged[0] = new int[2];
            jagged[1] = new int[4];
            jagged[2] = new int[1];

            jagged[0][0] = 10;
            jagged[0][1] = 20;

            jagged[1][0] = 30;
            jagged[1][1] = 40;
            jagged[1][2] = 50;
            jagged[1][3] = 60;

            jagged[2][0] = 70;
            */

            int[][] arr = new int[2][];// Declare the array
            arr[0] = new int[] { 11, 21, 56, 78 };// Initialize the array
            arr[1] = new int[] { 42, 61, 37, 41, 59, 63 };
            // Traverse array elements
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    Console.Write(arr[i][j] + " ");
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }

    }
}

