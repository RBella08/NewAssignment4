int[,] matrix = {
            {1, 2},
            {3, 4},
            {5, 6}
        };

        Console.WriteLine("Original Matrix (3x2):");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nTranspose Matrix (2x3):");
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write(matrix[j, i] + " ");
            }
            Console.WriteLine();
        }