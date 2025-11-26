public abstract class Dimensionables
{
    protected int hig;
    protected int ancho; 

    protected int profundidad;

    //metodos
    public abstract double CalcularLitros();

    public virtual string Dimensiones()
    {
        return "";
    }
}

public class Cubo : Dimensionables, Calculable3d
{
    protected double volumenCm3;
    public Cubo(int hig, int ancho, int profundidad)
    {
        this.hig = hig;
        this.ancho = ancho;
        this.profundidad = profundidad;
    }


    public double CalcularVolumen()
    {
        return  volumenCm3 = hig * ancho * profundidad; 
    }

    public override double CalcularLitros()
    {

          return volumenCm3 / 1000.0;

    }

    public override string Dimensiones()
    {
        return base.Dimensiones();
    }
}

/*
 public class Programa
{
    public static void Main()
    {
        Cubo cub= new Cubo(3,5,6);
        Console.WriteLine("El volumen del circulo es: "+ cub.CalcularVolumen()+" cm3");
        Console.WriteLine("Las dimensiones del circulo son: " + cub.Dimensiones());
    }
}
*/
