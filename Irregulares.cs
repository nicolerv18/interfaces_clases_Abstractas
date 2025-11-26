public abstract class Irregulares
{
    protected double Nombre;
    protected int anguloMayor;
    protected int anguloMneor;

    //metodos
    public virtual bool esConvexa()
    {
        return anguloMayor < 180;
    }

       public abstract bool ValidarDimensiones();




}

public class Trapecio: Irregulares, CalculableDiagonal, CalculableArea
{
    protected double BaseMayor;
    protected double BaseMenor;

    protected double Altura;


    

    public Trapecio(double BaseMayor, double BaseMenor, double Altura, int anguloMayor,int anguloMneor)
    {
        this.BaseMayor = BaseMayor;
        this.BaseMenor = BaseMenor;
        this.Altura=Altura;
        this.anguloMayor = anguloMayor;
        this.anguloMneor=anguloMneor;
    }

   public double CalcularDiagonal()
    {
         return Math.Sqrt(Math.Pow(BaseMayor - BaseMenor, 2) + Math.Pow(Altura, 2));

    }

    public double CalcularArea()
    {   
         return ((BaseMayor + BaseMenor) / 2.0) * Altura; 

    }

    public override bool ValidarDimensiones()
    {
        
      return anguloMayor > 0 && anguloMayor < 180;

    }

    public override bool esConvexa()
    {
        return base.esConvexa();
    }



}

 public class Programa
{
    public static void Main()
    {
      Trapecio trapi= new Trapecio(6, 4, 15,30,60);
      Console.WriteLine("la altura del trapecio es: "+ trapi.CalcularDiagonal());
    }


}

