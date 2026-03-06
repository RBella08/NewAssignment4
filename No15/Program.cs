 int[][] number = new int[3][];

        number[0] = new int[] { 5, 8 };
        number[1] = new int[] { 12, 3, 9 };
        number[2] = new int[] { 4, 15, 7, 6 };

        int largest = number[0][0];

        
        for (int i = 0; i < number.Length; i++)
        {
            for (int j = 0; j < number[i].Length; j++)
            {
                if (number[i][j] > largest)
                {
                    largest = number[i][j];
                }
            }
        }

        Console.WriteLine("Largest Number = " + largest);