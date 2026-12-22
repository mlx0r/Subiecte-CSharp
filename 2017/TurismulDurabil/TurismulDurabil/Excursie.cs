namespace TurismulDurabil;

internal enum FrecventaExcursie
{
    Anual, 
    Ocazional,
    Lunar
}

internal class Excursie
{
    public int Id { get; init; }
    public Localitate Oras { get; set; }
    public DateOnly? DataStart { get; init; }
    public DateOnly? DataFinal { get; init; }
    public FrecventaExcursie Frecventa { get; init; }
    public int? Zi { get; init; }
}
