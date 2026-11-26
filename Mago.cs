namespace PixelQuest;

public class Mago : Personaje
{
    public int Mana { get; set; }

    public Mago(string nombre, int mana) : base(nombre)
    {
        Mana = mana;
    }

    public override string Atacar()
    {
        return $"{Nombre} (Mago) canaliza {Mana} de maná y lanza una descarga arcana.";
    }
}