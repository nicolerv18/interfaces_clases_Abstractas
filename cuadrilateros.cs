public abstract class cuadrilateros1
{
    protected int lado;

    public virtual string DecirColor(string color)
    {
        return color;
    }

    public abstract string Angulo(int Angulo);


}

public class Cuadrado: cuadrilateros1, CalculablePerimetro
{
    public Cuadrado(int lado)
    {
        this.lado=lado;
    }

    public override string DecirColor(string color )
    {
        return $"soy de color: {color}";
    }

    public override string Angulo(int Angulo)
    {
        return $"Mi angulo es de: {Angulo}";
    }

    public double CalcularPerimetro()
    {
        return lado*4;
    }

}

/*
public class Programa
{
    public static void Main(string[] args)
    {
        Cuadrado cuadri= new Cuadrado(5);
        Console.WriteLine("El perimetro del cuadrado es: "+ cuadri.CalcularPerimetro());
        Console.WriteLine( cuadri.DecirColor("amarrillo"));
        Console.WriteLine( cuadri.Angulo(90));
    }
}
*/
