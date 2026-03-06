 int[,] matrix = new int[2, 2];

      
        Console.WriteLine("Enter 4 numbers for the 2x2 matrix:");

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write($"Enter value for position [{i},{j}]: ");
                matrix[i, j] = int.Parse(Console.ReadLine()!);
            }
        }

      
        Console.WriteLine("\nMatrix format:");

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }