namespace TurismulDurabil;

internal class Localitate
{
    public int Id { get; init; }
    public string Denumire { get; init; }

    public override string ToString() => Denumire;
}
