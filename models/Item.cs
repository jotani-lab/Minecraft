using Interfaz;

namespace models;

public enum TipoItem
{
    Bloque,
    Recurso,
    Herramienta,
    Arma,
    Armadura,
    Consumible
}

public class Item
{
    private string _nombre;

    public int Id { get; }
    public virtual string Nombre
    {
        get => _nombre;
        set => _nombre = value;
    }
    public TipoItem Tipo { get; }
    public int MaxStackSize { get; }

    public bool EsStackeable => MaxStackSize > 1;

    public Item(int id, string nombre, TipoItem tipo, int maxStackSize)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío.");

        if (maxStackSize < 1)
            throw new ArgumentOutOfRangeException(nameof(maxStackSize), "El stack máximo debe ser al menos 1.");

        Id = id;
        _nombre = nombre.Trim();
        Tipo = tipo;
        MaxStackSize = maxStackSize;
    }

    public void MostrarInformacion()
    {
        string estado = EsStackeable
            ? $"Sí, hasta {MaxStackSize} por ranura"
            : "No, ocupa una ranura completa";

        Console.WriteLine($"{Id}. {Nombre}");
        Console.WriteLine($"   Tipo: {Tipo}");
        Console.WriteLine($"   Stack máximo: {MaxStackSize}");
        Console.WriteLine($"   ¿Se stackea?: {estado}");

        if (this is IItem itemEncantable)
        {
            Console.WriteLine($"   Stats: {itemEncantable.Stats}");
            Console.WriteLine($"   Encantamientos: {itemEncantable.Encantamientos}");
        }
    }
}

public class RanuraInventario
{
    public Item Item { get; private set; }
    public int Cantidad { get; private set; }

    public RanuraInventario(Item item, int cantidad)
    {
        if (cantidad < 1)
            throw new ArgumentOutOfRangeException(nameof(cantidad));

        if (cantidad > item.MaxStackSize)
            throw new ArgumentException("La cantidad supera el stack máximo del ítem.");

        Item = item;
        Cantidad = cantidad;
    }

    public void ReemplazarItem(Item item)
    {
        Item = item;
    }

    public int Agregar(int cantidad)
    {
        if (cantidad < 1)
            throw new ArgumentOutOfRangeException(nameof(cantidad));

        int espacioDisponible = Item.MaxStackSize - Cantidad;
        int cantidadAgregada = Math.Min(cantidad, espacioDisponible);
        Cantidad += cantidadAgregada;

        return cantidad - cantidadAgregada;
    }

    public void Mostrar()
    {
        Console.WriteLine($"- {Item.Nombre} x{Cantidad} ({Item.Tipo})");

        if (Item is IItem itemEncantable)
        {
            Console.WriteLine($"  Stats: {itemEncantable.Stats}");
            Console.WriteLine($"  Encantamientos: {itemEncantable.Encantamientos}");
        }
    }
}
