using Interfaz;
using models;

namespace Minecraft.models
{
    public class ItemEncantable : Item, IItem
    {
        public string Stats {get; set;}
        public string Encantamientos {get; set;}

        public ItemEncantable(int id, string nombre, TipoItem tipo, int maxStackSize, string stats, string encantamientos)
            : base(id, nombre, tipo, maxStackSize)
        {
            if (tipo != TipoItem.Herramienta && tipo != TipoItem.Arma && tipo != TipoItem.Armadura)
                throw new ArgumentException("Solo herramientas, armas y armaduras pueden encantarse.", nameof(tipo));

            Stats = stats;
            Encantamientos = encantamientos;
        }

        public void MostrarStats()
        {
            Console.WriteLine($"Stats de {Nombre}: {Stats}");
        }

        public string ModificarStats() => $"Stats modificados para {Nombre}";

        public void Encantar() => Console.WriteLine($"{Nombre} ha sido encantado.");

        public void MostrarEncantamientos() =>
            Console.WriteLine($"Encantamientos de {Nombre}: {Encantamientos}");
    }
}