namespace Algorithmization.Practice;

public class Practice9
{
    public static void MainPractice9()
    {
        long[] line1 = Console.ReadLine().Split().Select(long.Parse).ToArray();
        int nSrc = (int)line1[0];
        long[] c = line1.Skip(1).ToArray();

        long[] line2 = Console.ReadLine().Split().Select(long.Parse).ToArray();
        long[] unluckySrc = line2.Skip(1).OrderBy(x => x).ToArray();

        long[] line3 = Console.ReadLine().Split().Select(long.Parse).ToArray();
        int nDst = (int)line3[0];
        long[] d = line3.Skip(1).ToArray();

        long[] line4 = Console.ReadLine().Split().Select(long.Parse).ToArray();
        long[] unluckyDst = line4.Skip(1).OrderBy(x => x).ToArray();

        long[] e = Console.ReadLine().Split().Select(long.Parse).ToArray();
        
        long totalMinUnits = 0;
        long multiplier = 1;

        for (int i = nSrc - 1; i >= 0; i--)
        {
            long realF = e[i] - CountLessOrEqual(unluckySrc, e[i]);
            totalMinUnits += realF * multiplier;
            if (i > 0) multiplier *= c[i - 1];
        }
        
        long[] t = new long[nDst];
        long remaining = totalMinUnits;

        for (int p = nDst - 1; p > 0; p--)
        {
            t[p] = remaining % d[p - 1];
            remaining /= d[p - 1];
        }
        t[0] = remaining;
        
        long[] s = new long[nDst];
        for (int p = 0; p < nDst; p++)
        {
            s[p] = ToVisible(t[p], unluckyDst);
        }

        Console.WriteLine(string.Join(" ", s));
    }


    private static long CountLessOrEqual(long[] sortedArray, long target)
    {
        int left = 0, right = sortedArray.Length;
        while (left < right)
        {
            int mid = left + (right - left) / 2;
            if (sortedArray[mid] <= target)
                left = mid + 1;
            else
                right = mid;
        }
        return left;
    }

   
    private static long ToVisible(long real, long[] sortedUnlucky)
    {
        long left = real;
        long right = real + sortedUnlucky.Length;

        while (left < right)
        {
            long mid = left + (right - left) / 2;
            if (mid - CountLessOrEqual(sortedUnlucky, mid) < real)
                left = mid + 1;
            else
                right = mid;
        }
        return left;
    }
}