using System;

class Program
{
    static void Main()
    {
        const int minutesPerDay = 24 * 60;
        const int windowSize = 3 * 60; // 180 minute readings

        // Illustrative RPM data: replace with the actual 1,440 readings if supplied.
        int[] requestsPerMinute = new int[minutesPerDay];
        for (int minute = 0; minute < minutesPerDay; minute++)
        {
            int hour = minute / 60;
            requestsPerMinute[minute] = 80 + (hour >= 18 && hour < 21 ? 150 : 0)
                + (minute % 17);
        }

        long windowSum = 0;
        for (int i = 0; i < windowSize; i++) windowSum += requestsPerMinute[i];

        long maxSum = windowSum;
        int bestStart = 0;

        for (int start = 1; start <= minutesPerDay - windowSize; start++)
        {
            windowSum += requestsPerMinute[start + windowSize - 1];
            windowSum -= requestsPerMinute[start - 1];
            if (windowSum > maxSum) { maxSum = windowSum; bestStart = start; }
        }

        int end = bestStart + windowSize;
        Console.WriteLine($"Busiest 3-hour window: {bestStart / 60:00}:{bestStart % 60:00} to {end / 60:00}:{end % 60:00}");
        Console.WriteLine($"Total requests in window: {maxSum}");
        Console.WriteLine($"Average requests per minute: {(double)maxSum / windowSize:F2}");
    }
}
