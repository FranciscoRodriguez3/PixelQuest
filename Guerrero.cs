namespace PixelQuest;

public class Guerrero : Personaje
{
    public int Fuerza { get; set; }

    public Guerrero(string nombre, int fuerza) : base(nombre)
    {
        Fuerza = fuerza;
    }

    public override string Atacar()
    {
        return $"{Nombre} (Guerrero) blande su espada con {Fuerza} de fuerza y asesta un tajo devastador.";
    }
}