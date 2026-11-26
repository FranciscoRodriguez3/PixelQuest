namespace PixelQuest;

public abstract class Personaje
{
    private string _nombre = string.Empty;

    public string Nombre
    {
        get => _nombre;
        protected set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El nombre del personaje no puede estar vacío.");
            }
            _nombre = value.Trim();
        }
    }

    protected Personaje(string nombre)
    {
        Nombre = nombre;
    }

    public abstract string Atacar();
}