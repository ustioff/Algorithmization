namespace Algorithmization.Practice;

public class Practice8
{
    public static void MainPractice7()
    {
        string[] cord = Console.ReadLine().Split(' ');
        int a= Convert.ToInt32(cord[0]);
        int b= Convert.ToInt32(cord[1]);
        int c= Convert.ToInt32(cord[2]);
        
        string[] S = Console.ReadLine().Split(' ');
        int Sx = Convert.ToInt32(S[0]);
        int Sy = Convert.ToInt32(S[1]);
        int Sz = Convert.ToInt32(S[2]);
        
        string[] F = Console.ReadLine().Split(' ');
        int Fx = Convert.ToInt32(F[0]);
        int Fy = Convert.ToInt32(F[1]);
        int Fz = Convert.ToInt32(F[2]);

        double r;
        if ((Fx == 0 && Sx == 0) || (Fx == a&& Sx == a) ||
            (Fy == 0 && Sy == 0) || (Fy == b&& Sy == b) ||
            (Fz == 0 && Sz == 0) || (Fz == c&& Sz == c))
        {
            r = Math.Sqrt(Math.Pow(Fx - Sx, 2) + Math.Pow(Fy - Sy, 2) + Math.Pow(Fz - Sz, 2));
        }

        if ((Fx == 0 && Sx == a) || (Fx == a&& Sx == 0))
        {
            r =  new[]
            {
                Math.Sqrt(Math.Pow(a+ Fy + Sy,2) +  Math.Pow(Fz - Sz,2)),             // через переднюю стену (y=0)
                Math.Sqrt(Math.Pow(a+ (b- Fy) + (b- Sy),2)+ Math.Pow(Fz - Sz,2)), // через заднюю стену (y=B)
                Math.Sqrt(Math.Pow(a+ Fz + Sz,2) + Math.Pow(Fy - Sy,2)),             // через пол (z=0)
                Math.Sqrt(Math.Pow(a+ (c- Fz) + (c- Sz),2) + Math.Pow(Fy - Sy,2))  // через потолок (z=C)
            }.Min();
        }

        if ((Fy == 0 && Sy == b) || (Fy == b&& Sy == 0))
        {
            r = new[]
            {
                Math.Sqrt(Math.Pow(b+ Fx + Sx,2) + Math.Pow(Fz - Sz,2)),
                Math.Sqrt(Math.Pow(b+ (a- Fx) + (a- Sx),2)+ Math.Pow(Fz - Sz,2)),
                Math.Sqrt(Math.Pow(b+ Fz + Sz,2)+ Math.Pow(Fx - Sx,2)),
                Math.Sqrt(Math.Pow(b+ (c- Fz) + (c- Sz),2)+ Math.Pow(Fx - Sx,2))
            }.Min();
        }

        if ((Fz == 0 && Sz == c) || (Fz == c&& Sz == 0))
        {
            r = new[]
            {
                Math.Sqrt(Math.Pow(c+ Fx + Sx,2)+ Math.Pow(Fy - Sy,2)),
                Math.Sqrt(Math.Pow(c+ (a- Fx) + (a- Sx),2)+ Math.Pow(Fy - Sy,2)),
                Math.Sqrt(Math.Pow(c+ Fy + Sy,2)+ Math.Pow(Fx - Sx,2)),
                Math.Sqrt(Math.Pow(c+ (b- Fy) + (b- Sy),2)+ Math.Pow(Fx - Sx,2))
            }.Min();
        }

        double dx = Math.Abs(Fx - Sx);
        double dy = Math.Abs(Fy - Sy);
        double dz = Math.Abs(Fz - Sz);

        if ((Fx == 0 || Fx == a) && (Sy == 0 || Sy == b) ||
            (Fy == 0 || Fy == b) && (Sx == 0 || Sx == a))
        {
            r = Math.Sqrt(Math.Pow(dx + dy,2)+ Math.Pow(dz,2));
        }

        if ((Fx == 0 || Fx == a) && (Sz == 0 || Sz == c) ||
            (Fz == 0 || Fz == c) && (Sx == 0 || Sx == a))
        {
            r = Math.Sqrt(Math.Pow(dx + dz,2)+ Math.Pow(dy,2));
        }

        r = Math.Sqrt(Math.Pow(dy + dz,2)+ Math.Pow(dx,2));
        Console.Out.WriteLine(r);
    }
}