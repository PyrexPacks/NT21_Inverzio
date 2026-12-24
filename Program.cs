using System;

class Program
{
    static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        
        ReadOnlySpan<char> bemenetSpan = Console.ReadLine().AsSpan().Trim();
        
        int[] tomb = new int[n+1];
        
        for (int i = 1; i <= n; i++)
        {
            int val;
            int whitespace = bemenetSpan.IndexOf(' ');
            
            if (whitespace == -1)   
            {
                val = int.Parse(bemenetSpan);
            }
            else
            {
                val = int.Parse(bemenetSpan.Slice(0, whitespace));
                bemenetSpan = bemenetSpan.Slice(whitespace + 1).TrimStart();
            }

            tomb[val] = i;
        }

        int minId = n + 1;
        int legjobbTavolsag = 0;
        int legjobbI = -1;
        int legjobbJ = -1;

        for (int value = n; value >= 1; value--)
        {
            int mostaniId = tomb[value];

            if (minId < mostaniId)
            {
                int tavolsag = mostaniId - minId;
                if (tavolsag > legjobbTavolsag)
                {
                    legjobbI = minId;
                    legjobbJ = mostaniId;
                    legjobbTavolsag = tavolsag;
                }
            }
            else
            {
                minId = mostaniId;
            }
        }
        Console.WriteLine(legjobbTavolsag == 0 ? "-1":$"{legjobbI} {legjobbJ}");
    }
}