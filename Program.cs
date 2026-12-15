using System;
using models;
using MinecraftItem = models.Item;

public class Program
{
    public static void Main()
    {
        var catalogo = new List<MinecraftItem>
        {
            new Minecraft.models.ItemEncantable(
                1, "Pico de diamante", TipoItem.Herramienta, 1,
                "Durabilidad: 100; Daño: 5", "Ninguno"),
            new Minecraft.models.ItemEncantable(
                2, "Espada de hierro", TipoItem.Arma, 1,
                "Durabilidad: 100; Daño: 6", "Ninguno"),
            new(3, "Bloque de tierra", TipoItem.Bloque, 64),
            new(4, "Manzana", TipoItem.Consumible, 64),
            new(5, "Ender Pearl", TipoItem.Recurso, 16),
            new Minecraft.models.ItemEncantable(
                6, "Casco de hierro", TipoItem.Armadura, 1,
                "Defensa: 2; Durabilidad: 165", "Ninguno")
        };

        var inventario = new List<RanuraInventario>
        {
            new(catalogo[2], 32),
            new(catalogo[3], 12),
            new(catalogo[0], 1)
        };

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== INVENTARIO ESTILO MINECRAFT ===");
            Console.WriteLine("1. Ver inventario");
            Console.WriteLine("2. Consultar catálogo de ítems");
            Console.WriteLine("3. Agregar un ítem al inventario");
            Console.WriteLine("4. Encantar un ítem del inventario");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");

            switch (Console.ReadLine())
            {
                case "1":
                    MostrarInventario(inventario);
                    break;
                case "2":
                    MostrarCatalogo(catalogo);
                    break;
                case "3":
                    AgregarItem(catalogo, inventario);
                    break;
                case "4":
                    EncantarItem(inventario);
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }
    }

    static void MostrarInventario(List<RanuraInventario> inventario)
    {
        Console.WriteLine("\n--- Inventario actual ---");

        if (inventario.Count == 0)
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        foreach (var ranura in inventario)
            ranura.Mostrar();
    }

    static void MostrarCatalogo(List<MinecraftItem> catalogo)
    {
        Console.WriteLine("\n--- Catálogo ---");

        foreach (var item in catalogo)
        {
            item.MostrarInformacion();
            Console.WriteLine();
        }
    }

    static void AgregarItem(List<MinecraftItem> catalogo, List<RanuraInventario> inventario)
    {
        MostrarCatalogo(catalogo);
        Console.Write("Ingrese el ID del ítem: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        MinecraftItem? item = catalogo.Find(i => i.Id == id);
        if (item is null)
        {
            Console.WriteLine("No existe un ítem con ese ID.");
            return;
        }

        Console.Write("Ingrese la cantidad: ");
        if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad < 1)
        {
            Console.WriteLine("Cantidad no válida.");
            return;
        }

        int cantidadOriginal = cantidad;
        while (cantidad > 0)
        {
            var ranura = inventario.Find(r =>
                r.Item.Id == item.Id && r.Cantidad < item.MaxStackSize);

            if (ranura is not null)
            {
                cantidad = ranura.Agregar(cantidad);
            }
            else
            {
                int cantidadEnRanura = Math.Min(cantidad, item.MaxStackSize);
                inventario.Add(new RanuraInventario(item, cantidadEnRanura));
                cantidad -= cantidadEnRanura;
            }
        }

        Console.WriteLine($"Se agregó {item.Nombre} x{cantidadOriginal}.");
    }

    static void EncantarItem(List<RanuraInventario> inventario)
    {
        var ranurasEncantables = inventario
            .Where(ranura => ranura.Item is Interfaz.IItem)
            .ToList();

        if (ranurasEncantables.Count == 0)
        {
            Console.WriteLine("No hay ítems encantables en el inventario.");
            return;
        }

        Console.WriteLine("\n--- Ítems encantables ---");
        for (int i = 0; i < ranurasEncantables.Count; i++)
            Console.WriteLine($"{i + 1}. {ranurasEncantables[i].Item.Nombre}");

        Console.Write("Elegí un ítem: ");
        if (!int.TryParse(Console.ReadLine(), out int seleccion) ||
            seleccion < 1 || seleccion > ranurasEncantables.Count)
        {
            Console.WriteLine("Selección no válida.");
            return;
        }

        var ranura = ranurasEncantables[seleccion - 1];
        var item = (Interfaz.IItem)ranura.Item;

        Console.WriteLine("1. Irrompible III");
        Console.WriteLine("2. Lucky III");
        Console.Write("Elegí un encantamiento: ");

        MinecraftItem? itemEncantado = Console.ReadLine() switch
        {
            "1" => new models.IrrompibleIII(item),
            "2" => new models.LuckyIII(item),
            _ => null
        };

        if (itemEncantado is null)
        {
            Console.WriteLine("Encantamiento no válido.");
            return;
        }

        ranura.ReemplazarItem(itemEncantado);
        Console.WriteLine($"Se aplicó el encantamiento a {itemEncantado.Nombre}.");
    }
}