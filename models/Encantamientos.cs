using Interfaz;

namespace models;

public abstract class EncantarDecorator : Item, IItem
{
    private readonly IItem _item;

    protected abstract string NombreEncantamiento { get; }
    protected abstract string StatAgregado { get; }

    protected EncantarDecorator(IItem item)
        : base(item.Id, item.Nombre, item.Tipo, item.MaxStackSize)
    {
        _item = item;
    }

    public override string Nombre
    {
        get => $"{_item.Nombre} ({NombreEncantamiento})";
        set => _item.Nombre = value;
    }

    public string Stats
    {
        get => Agregar(_item.Stats, StatAgregado);
        set => _item.Stats = value;
    }

    public string Encantamientos
    {
        get => Agregar(_item.Encantamientos, NombreEncantamiento);
        set => _item.Encantamientos = value;
    }

    public void MostrarStats() =>
        Console.WriteLine($"Stats de {Nombre}: {Stats}");

    public string ModificarStats() => Stats;

    public void Encantar() =>
        Console.WriteLine($"{Nombre} encantado con {Encantamientos}.");

    public void MostrarEncantamientos() =>
        Console.WriteLine($"Encantamientos de {Nombre}: {Encantamientos}");

    private static string Agregar(string actual, string nuevo) =>
        string.IsNullOrWhiteSpace(actual) || actual == "Ninguno"
            ? nuevo
            : $"{actual}, {nuevo}";
}

public sealed class IrrompibleIII : EncantarDecorator
{
    public IrrompibleIII(IItem item) : base(item) { }

    protected override string NombreEncantamiento => "Irrompible III";
    protected override string StatAgregado => "+100 de durabilidad";
}

public sealed class LuckyIII : EncantarDecorator
{
    public LuckyIII(IItem item) : base(item) { }

    protected override string NombreEncantamiento => "Lucky III";
    protected override string StatAgregado => "+3 de suerte";
}
