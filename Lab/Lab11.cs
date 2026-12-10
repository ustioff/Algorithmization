namespace Lab;

public class Lab11
{
    public static double Ex1(int a)
    {
        if (a < 0)
        {
            Console.WriteLine("Отрицательые");
        }
        if (a <= 1)
        {
            return 1;
        }

        return Ex1(a - 1) * a;

    }
    
    public static int Ex2(int n)
    {
        if (n == 0||n == 1)
        {
            return 0;
        }
        if (n == 2)
        {
            return 1;
        }
        return Ex2(n - 1) + Ex2(n - 2);
    }
    
    public static string Ex3(string text)
    {
        return text[-1] + Ex3(text.Substring(0, text.Length - 1));
    }

    public static int Ex4(int s, params int[] numbers)
    {
        numbers = numbers.OrderBy(x => x).ToArray();
        int n  = numbers.Length - 1;
        if (s == numbers[n])
        {
            return 1;
        }

        if (s - numbers[n] < 0)
        {
            return 0;
        }

        return Ex4(s - numbers[n], numbers) + Ex4(s, numbers[0..n]);
    }
    
    public static int Ex5(int a)
    {
        a = Math.Abs(a);
        if (a < 10)
        {
            return a;
        }
        return a % 10 + Ex5(a / 10);
    }

    public static int Ex6(int i)
    {
        if (i == 1)
        {
            return 1;
        }

        if (i % 2 == 0)
        {
            return  Ex6(i / 2) * 10;
        }
        else
        {
            return 1 + Ex6(i / 2) * 10;
        }
    }

    public static int Ex7(int a, int b)
    {
        int r = Math.Max(a, b) % Math.Min(a, b);
        if (r == 0)
        {
            return Math.Min(a, b);
        }
        return Ex7(Math.Min(a, b), r);
    }

    public static int Ex8(int a, int[] m)
    {
        int i = (m.Length - 1) / 2;
        if (m[i] == a)
        {
            return i;
        }
        else if(a < m[i])
        {
            return Ex8(a, m[0..i]);
        }
        else
        {
            return i + 1 + Ex8(a, m[(i + 1)..m.Length]);
        }
    }

    public static void Ex9(List<int> m, int i,List<int> t, List<List<int>> result)
    {
        if (i == m.Count)
        {
            result.Add(t);
            return;
        }
        Ex9(m, i+ 1, t, result);
        t.Add(m[i]);
        Ex9(m, i + 1, t, result);
    }
}