using System;
using Minecraft.Interfaz;
using Minecraft.models;
using models;
using MinecraftItem = models.Item;

public class Program
{
    public static void Main()
    {
        var catalogo = new List<MinecraftItem>
        {
            new ItemEncantable(1, "Pico de diamante", TipoItem.Herramienta, 1, "Velocidad de minado: 1.2"),
            new ItemEncantable(2, "Espada de hierro", TipoItem.Arma, 1, "Daño: 6"),
            new(3, "Bloque de tierra", TipoItem.Bloque, 64),
            new(4, "Manzana", TipoItem.Consumible, 64),
            new(5, "Ender Pearl", TipoItem.Recurso, 16),
            new ItemEncantable(6, "Espada de oro", TipoItem.Arma, 1, "Daño: 4")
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
            Console.WriteLine("5. Encantar objeto");
            Console.WriteLine("4. Salir");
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
                    return;
                case "5":
                    EncantarObjeto(inventario);
                    break;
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

    static void EncantarObjeto(List<RanuraInventario> inventario)
    {
        var objetosEncantables = inventario
            .Where(ranura => ranura.Item.PuedeEncantarse)
            .ToList();

        if (objetosEncantables.Count == 0)
        {
            Console.WriteLine("\n--- Encantar objeto ---");
            Console.WriteLine("No hay armas o herramientas encantables en el inventario.");
            return;
        }

        Console.WriteLine("\n--- Seleccione el objeto que desea encantar ---");
        for (int i = 0; i < objetosEncantables.Count; i++)
        {
            var ranura = objetosEncantables[i];
            Console.WriteLine($"{i + 1}. {ranura.Item.Nombre} x{ranura.Cantidad} ({ranura.Item.Tipo})");
        }

        Console.Write("Ingrese el número del objeto: ");
        if (!int.TryParse(Console.ReadLine(), out int seleccionObjeto) ||
            seleccionObjeto < 1 ||
            seleccionObjeto > objetosEncantables.Count)
        {
            Console.WriteLine("Selección de objeto no válida.");
            return;
        }

        var objetoSeleccionado = objetosEncantables[seleccionObjeto - 1].Item;
        if (objetoSeleccionado is not IItemEncantable itemEncantable)
        {
            Console.WriteLine("El objeto seleccionado no admite encantamientos.");
            return;
        }

        var opciones = new List<(string Nombre, Func<IItemEncantable, EncantamientoBase> Crear)>();
        if (objetoSeleccionado.Tipo == TipoItem.Arma)
            opciones.Add(("Afilado V", item => new AfiladoV(item)));

        opciones.Add(("Irrompible III", item => new IrrompibleIII(item)));

        Console.WriteLine("\n--- Seleccione el encantamiento ---");
        for (int i = 0; i < opciones.Count; i++)
            Console.WriteLine($"{i + 1}. {opciones[i].Nombre}");

        Console.Write("Ingrese el número del encantamiento: ");
        if (!int.TryParse(Console.ReadLine(), out int seleccionEncantamiento) ||
            seleccionEncantamiento < 1 ||
            seleccionEncantamiento > opciones.Count)
        {
            Console.WriteLine("Selección de encantamiento no válida.");
            return;
        }

        var opcion = opciones[seleccionEncantamiento - 1];
        var encantamiento = opcion.Crear(itemEncantable);
        encantamiento.Encantar();

        Console.WriteLine($"\nSe aplicó {opcion.Nombre} a {objetoSeleccionado.Nombre}.");
        Console.WriteLine(itemEncantable.ModificarStats());
        Console.WriteLine(itemEncantable.VerEncantamientos());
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
}