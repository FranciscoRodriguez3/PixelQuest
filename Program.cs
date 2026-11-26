using PixelQuest;

List<Personaje> equipo = new List<Personaje>
{
    new Guerrero("Thorin", 25),
    new Mago("Lyra", 80),
    new Arquero("Kael", 95)
};

Console.WriteLine("=== BITÁCORA DE BATALLA - PIXELQUEST ===");

foreach (Personaje heroe in equipo)
{
    string reporteAtaque = heroe.Atacar();
    Console.WriteLine(reporteAtaque);
}