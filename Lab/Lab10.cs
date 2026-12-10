namespace Lab;

public class Lab10
{
    public static int Ex1(int a, int b)
    {
        return a + b;
    }

    public static bool Ex2(int a)
    {
        if (a % 2 == 0)
        {
            return true;
        }

        return false;
    }
    
    public static string Ex3(params string[] text)
    {
        return String.Join("", text);
    }
    
    public  static void Ex4(ref int a, ref int b)
    {
        int c = a;
        a = b;
        b = c;
    }
    
    public static double Ex5(double a, double b,  out double ost)
    {
        ost = a % b;
        return a / b;
    }

    public static double Ex6(params double[] a)
    {
        double c = 0;
        foreach (var i in a)
        {
            c += i;
        }

        return c;
    }

    public static double Ex7(double a, double b, string op)
    {
        switch (op)
        {
            case "+": return a + b;
            case "-": return a - b;
            case "*": return a * b;
            case ":": return a / b;
        }

        return 0;
    }

    public static double Ex8_1(int a)
    {
        if (a <= 1)
        {
            return 1;
        }

        return Ex8_1(a - 1) * a;

    }
    public static double Ex8_2(int a)
    {
        int k = 1;
        for (int i = 2; i <= a; i++)
        {
            k *= i;
        }
        return k;

    }

    public static int Ex9(String text)
    {
        text = text.ToLower();
        int k = text.Count(c => "aeiou".Contains(c));
        return k;
    }

    public static int Ex10(string text, string pod)
    {
        for (int i = 0; i < text.Length - pod.Length + 1; i++)
        {
            if (text.Substring(i, pod.Length).Contains(pod))
            {
                return i;
            }
        }

        return -1;
    }

    public static string Ex11(string text)
    {
        string[] texts = text.Split();
        return String.Join(" ", texts.Reverse());
    }

    public static int Ex12_1(int n)
    {
        if (n == 0||n == 1)
        {
            return 0;
        }
        if (n == 2)
        {
            return 1;
        }
        return Ex12_1(n - 1) + Ex12_1(n - 2);
    }
    
    public static int Ex12_2(int n)
    {
        int a1 = 1;
        int a2 = 1;
        while (n >= 1)
        {
            int c = a1;
            a1 += a2;
            a2 = c;
            n -= 1;
        }

        return a1;
    }

    public static int[] Ex13(int[] a)
    {
        return a.Distinct().ToArray();
    }
    
    public static string Ex14(string[] a)
    {
        for (int i = 1; i <= a.Length; i++)
        {
            string pre = a[0].Substring(0, i);
            if (a.Count(k => k.Substring(0,i).Contains(pre)) != a.Length)
            {
                if (i-1 == 0)
                {
                    return "";
                }
                return a[0].Substring(0, i - 1);
            }
        }

        return a[0];
    }


    public static bool Ex15(string text1, string text2)
    {
        string[] a1 = text1.Split("");
        string[] a2 = text2.Split("");
        if (a1.Length == a2.Length)
        {
            Array.Sort(a1);
            Array.Sort(a2);
            for (int i = 0; i < a1.Length; i++)
            {
                if (a1[i] != a2[i])
                {
                    return false;
                }
            }
        }
        else
        {
            return false;
        }
        return true;
    }

    public static int Ex16(int a)
    {
        a = Math.Abs(a);
        if (a < 10)
        {
            return a;
        }
        return a % 10 + Ex16(a / 10);
    }
}