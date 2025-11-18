using System;

namespace Array
{
    class Program
    {
        static T[] toTwoParts<T>(T[] array)
        {
            
            int size = array.Length;
            int half = size/ 2;
            T[] newArray = new T[size];

            for (int i = 0; i < half; i++)
            {
                newArray[i] = array[i + half];
            }
            for (int i = half; i < size; i++)
            {
                newArray[i] = array[i - half];         
            }

            return newArray;

        }
        static void Main()
        {
            int[] array = { 1, 2, 3, 4, 5, 6, 7, 8 };

            int[] array_two = toTwoParts(array);

            //ВЫВОД ЧЕРЕЗ ЗАПЯТЫЕ
            for (int i = 0; i < array_two.Length; i++)
            {
                if (i < array_two.Length - 1)
                {
                    Console.Write(array_two[i] + ", ");
                }
                else
                {
                    Console.Write(array_two[i]);
                }
            }
            Console.WriteLine();

            //С УКАЗАНИЕМ АЙДИ
            for (int i = 0; i < array_two.Length; i++)
            {
                if (i < array_two.Length - 1)
                {
                    Console.Write($"[{i}]:{array_two[i]}, ");
                }
                else
                {
                    Console.Write($"[{i}]:{array_two[i]}");
                }

                }
        }
    }
}