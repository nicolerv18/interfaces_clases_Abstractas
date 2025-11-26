public abstract class Triangulos{

    protected string tipo;
    protected double cateto1;
    protected double cateto2;
    

    //metodos 

    public abstract string DecirTipo();

    public virtual double AnguloMayor_menor( int angulo1, int angulo2)
     {
      return Math.Max(angulo1,angulo2);
    }

    
}

public class TrianguloRecto: Triangulos, CalHipotenusa
{
    public TrianguloRecto(string tipo, double cateto1, double cateto2)
    {
        this.tipo=tipo;
        this.cateto1=cateto1;
        this.cateto2=cateto2;
    }

    public override string DecirTipo()
    {
        return $"Es un triangulo tipo: {tipo}";
    }

    public override double AnguloMayor_menor( int angulo1, int angulo2)
     {
      return Math.Min(angulo1,angulo2);
    }

    public double CalcularHipotenusa()
    {
        return Math.Sqrt(cateto1 * cateto1 + cateto2 * cateto2);

    }
}
 /* public class Programa
{
    public static void Main()
    {
        TrianguloRecto triangu= new TrianguloRecto("Recto", 23,45);
        Console.WriteLine("La hipotenusa del trinagulo es: "+ triangu.CalcularHipotenusa());
        Console.WriteLine(triangu.DecirTipo());
        Console.WriteLine("El angulo menor es: " +triangu.AnguloMayor_menor(30,60));
    }
}
*/
