int[,] numbers = {
            {1, 2, 3},
            {4, 5, 6},
            {7, 8, 9}
        };

        int count = 0;


        for (int i = 0; i < numbers.GetLength(0); i++)
        {
            for (int j = 0; j < numbers.GetLength(1); j++)
            {
                if (numbers[i, j] % 2 == 0)
                {
                    count++;
                }
            }
        }

        Console.WriteLine("Number of even elements: " + count);