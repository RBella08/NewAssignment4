int[,] numbers = {
            {1, 2, 3},
            {4, 5, 6},
            {7, 8, 9}
        };

        
        for (int j = 0; j < numbers.GetLength(1); j++)
        {
            int sum = 0;

            
            for (int i = 0; i < numbers.GetLength(0); i++)
            {
                sum += numbers[i, j];
            }

            Console.WriteLine("Sum of column " + j + " = " + sum);
        }