using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] orderValues = { 10, 20, 30, 40, 50, 60, 70, 80 };
        int giftCardValue = 90;

        int left = 0, right = orderValues.Length - 1;
        var pairs = new List<string>();

        while (left < right)
        {
            int sum = orderValues[left] + orderValues[right];
            if (sum == giftCardValue)
            {
                pairs.Add($"({orderValues[left]}, {orderValues[right]})");
                int leftValue = orderValues[left], rightValue = orderValues[right];
                while (left < right && orderValues[left] == leftValue) left++;
                while (left < right && orderValues[right] == rightValue) right--;
            }
            else if (sum < giftCardValue) left++;
            else right--;
        }

        Console.WriteLine("Matching pairs: " + (pairs.Count == 0 ? "None" : string.Join(", ", pairs)));
    }
}
