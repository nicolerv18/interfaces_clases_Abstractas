public abstract class Circuferencias 
{
    protected int  radio;

  
     //Metodos Virtuales  y abstractos 
    public abstract  string DecirNombre();

    public virtual int Rotar()
    {
        return radio;
    }

 

}

public class Circulo: Circuferencias, CalculableArea
{

    public Circulo(int radio)
    {
        this.radio=radio;
    }

    public double CalcularArea()
    {
        return Math.PI * radio * radio;
    }

    public override string DecirNombre()
    {
        return "Soy un circulo";
    }   
 
}

/* public class Programa
{
    public static void Main()
    {
        Circulo cr1 = new Circulo(2);
        Console.WriteLine("El area del circulo es: " + cr1.CalcularArea());
        Console.WriteLine(cr1.DecirNombre());
    }
}
*/
