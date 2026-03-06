int[,] numbers = {
            {3, 7, 2},
            {9, 5, 1},
            {4, 8, 6}
        };

        int largest = numbers[0, 0];

        
        for (int i = 0; i < numbers.GetLength(0); i++)
        {
            for (int j = 0; j < numbers.GetLength(1); j++)
            {
                if (numbers[i, j] > largest)
                {
                    largest = numbers[i, j];
                }
            }
        }

        Console.WriteLine("Largest element is: " + largest);