namespace ConsoleApp1;

class Vector {
    
    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }

    public static Vector operator +(Vector p1, Vector p2  )
    {
        var New_Vector = new Vector()
        {
            X = p1.X + p2.X,
            Y = p1.Y + p2.Y,
            Z = p1.Z + p2.Z
        };
        return New_Vector;
    }

    public static Vector operator -(Vector p1, Vector p2)
    {
        var NeW_Vector = new Vector()
        {
            X = p1.X - p2.X,
            Y = p1.Y - p2.Y,
            Z = p1.Z - p2.Z
        };
        return NeW_Vector;
    }
    public static Vector operator *(Vector p1, double eded)
    {
        return new Vector() { X = p1.X * eded, Y = p1.Y * eded, Z = p1.Z * eded };
    }
    
    public static Vector operator /(Vector p1, Vector p2)
    {
        if (p2.X == 0 || p2.Y == 0 ||  p2.Z == 0)
        {
            throw new Exception("0 bolune bilmez");
        }
        var NeW_Vector = new Vector()
        {
            X = p1.X / p2.X,
            Y = p1.Y / p2.Y,
            Z = p1.Z / p2.Z
        };
        return NeW_Vector;
    }

    public static bool operator >(Vector p1, Vector p2)
    {
        return p1.X > p2.X && p1.Y > p2.Y && p1.Z > p2.Z ;

    }
    
    public static bool operator <(Vector p1, Vector p2)
    {
        return p1.X < p2.X && p1.Y < p2.Y && p1.Z < p2.Z;
    }
    public static bool operator <=(Vector p1, Vector p2)
    {
        return p1.X <= p2.X && p1.Y <= p2.Y && p1.Z <= p2.Z;
    }
    
    public static bool operator >=(Vector p1, Vector p2)
    {
        return p1.X >= p2.X && p1.Y >= p2.Y && p1.Z >= p2.Z;

    }
    
    public static bool operator ==(Vector p1, Vector p2)
    {
        return p1.X == p2.X && p1.Y == p2.Y && p1.Z == p2.Z;
    }

    public static bool operator !=(Vector p1, Vector p2)
    {
        return p1.X != p2.X || p1.Y != p2.Y || p1.Z != p2.Z;
    }
    
    
    public override string ToString()
    {
        return $"X: {X},Y: {Y},Z: {Z}";
    }
    

    public override  bool Equals(object? obj)
    {
        var digerVector = obj as Vector;
       if(digerVector ==null)
       {
           return false;
       }

       return this.X == digerVector.X && this.Y == digerVector.Y && this.Z == digerVector.Z;
    }

   
}

static class Program
{
    static void Main(string[] args)
    {
        var arr1 = new Vector()
        {
            X=10,
            Y=102,
            Z=103
        };
        var arr2 = new Vector()
        {
            X=90,
            Y=902,
            Z=303
        };

        var NewVector = arr1 + arr2;
        Console.Write("Toplama: ");
        Console.WriteLine(NewVector);
        
        var NewVector2 = arr1 - arr2;
        Console.Write("Cıxma: ");
        Console.WriteLine(NewVector2);
        
        var NewVector3 = arr1 * 5;
        Console.Write("Vurma: ");
        Console.WriteLine(NewVector3);
        
        var NewVector4 = arr1 / arr2;
        Console.Write("Bolme: ");
        Console.WriteLine(NewVector4);
        
        Console.WriteLine($"arr1 > arr2: {arr1 > arr2}");   
        Console.WriteLine($"arr1 < arr2: {arr1 < arr2}");   
        Console.WriteLine($"arr1 == arr2: {arr1 == arr2}"); 
        Console.WriteLine($"arr1 != arr2: {arr1 != arr2}");
        
        
        
        
        
        
 


    }
}