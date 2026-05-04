
using System;
using System.Linq;
using System.Collections.Generic;

class StatisticsProgram
{
    static void Main()
    {
        int[] data = {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
            83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
            62, 109, 105, 183, 110
        };

        Array.Sort(data);

        double mean = data.Average();
        double median = GetMedian(data);
        double variance = data.Select(x => Math.Pow(x - mean, 2)).Average();
        double stdDev = Math.Sqrt(variance);

        Console.WriteLine("Mean: " + mean);
        Console.WriteLine("Mode: " + GetMode(data));
        Console.WriteLine("Median: " + median);
        Console.WriteLine("Variance: " + variance);
        Console.WriteLine("P20: " + GetPercentile(data, 20));
        Console.WriteLine("P50: " + GetPercentile(data, 50));
        Console.WriteLine("Q1: " + GetPercentile(data, 25));
        Console.WriteLine("Q2: " + median);
        Console.WriteLine("Q3: " + GetPercentile(data, 75));
        Console.WriteLine("Range: " + (data.Max() - data.Min()));
        Console.WriteLine("Interquartile Range: " +
            (GetPercentile(data, 75) - GetPercentile(data, 25)));
        Console.WriteLine("Standard Deviation: " + stdDev);
        Console.WriteLine("Summation of Deviations: " +
            data.Sum(x => (x - mean)));
    }

    static double GetMedian(int[] data)
    {
        int n = data.Length;
        if (n % 2 == 0)
            return (data[n / 2 - 1] + data[n / 2]) / 2.0;
        else
            return data[n / 2];
    }

    static int GetMode(int[] data)
    {
        return data.GroupBy(x => x)
                   .OrderByDescending(g => g.Count())
                   .First().Key;
    }

    static double GetPercentile(int[] sortedData, double percentile)
    {
        double position = (percentile / 100.0) * (sortedData.Length + 1);

        if (position < 1) return sortedData[0];
        if (position >= sortedData.Length) return sortedData[sortedData.Length - 1];

        int lower = (int)position - 1;
        double fraction = position - Math.Floor(position);

        return sortedData[lower] +
               fraction * (sortedData[lower + 1] - sortedData[lower]);
    }
}

