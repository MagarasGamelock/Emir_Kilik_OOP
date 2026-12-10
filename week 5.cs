using System;

class Program
{
    static void Main(string[] args)
    {
        int[] scores = { 45, 80, 62, 30, 95 };

        Console.WriteLine(MaxOf(scores));
        Console.WriteLine(CountAbove(scores, 50));

        Console.ReadLine();
    }

    static int MaxOf(int[] nums)
    {
        int biggest = nums[0];
        foreach (int num in nums)
        {
            if (num > biggest)
                biggest = num;
        }
        return biggest;
    }

    static int CountAbove(int[] nums, int limit)
    {
        int count = 0;
        foreach (int num in nums)
        {
            if (num > limit)
                count++;
        }
        return count;
    }
}
