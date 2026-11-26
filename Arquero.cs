namespace PixelQuest;

public class Arquero : Personaje
{
    public int Precision { get; set; }

    public Arquero(string nombre, int precision) : base(nombre)
    {
        Precision = precision;
    }

    public override string Atacar()
    {
        return $"{Nombre} (Arquero) apunta con {Precision}% de precisión y dispara una flecha certera.";
    }
}