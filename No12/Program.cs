    int[][] number = new int[3][];

       
        number[0] = new int[2] { 1, 2 };
        number[1] = new int[3] { 3, 4, 5 };
        number[2] = new int[4] { 6, 7, 8, 9 };

        // Print elements
        for (int i = 0; i < number.Length; i++)
        {
            for (int j = 0; j < number[i].Length; j++)
            {
                Console.Write(number[i][j] + " ");
            }
            Console.WriteLine();
        }