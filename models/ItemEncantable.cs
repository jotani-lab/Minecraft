using Minecraft.Interfaz;
using models;

namespace Minecraft.models
{
    public class ItemEncantable : Item, IItemEncantable
    {
        public string Stats { get; set; }
        public string Encantamientos { get; set; } = "";
        public override bool PuedeEncantarse => true;

        public ItemEncantable(int id, string nombre, TipoItem tipo, int maxStack, string stats)
            : base(id, nombre, tipo, maxStack)
        {
            if (tipo is not (TipoItem.Arma or TipoItem.Herramienta))
                throw new ArgumentException("Solo las armas y herramientas pueden encantarse.", nameof(tipo));

            if (string.IsNullOrWhiteSpace(stats))
                throw new ArgumentException("Las estadísticas no pueden estar vacías.", nameof(stats));

            Stats = stats;
        }

        public string ModificarStats() => $"Stats: {Stats}";

        public void AgregarEncantamiento(string nombre, string stat)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del encantamiento no puede estar vacío.", nameof(nombre));

            if (string.IsNullOrWhiteSpace(stat))
                throw new ArgumentException("El efecto del encantamiento no puede estar vacío.", nameof(stat));
            
            if (string.IsNullOrWhiteSpace(Encantamientos))
            {
                Nombre = $"{Nombre} encantado";
            }

            Stats = $"{Stats} | {stat}";
            Encantamientos = string.IsNullOrWhiteSpace(Encantamientos)
                ? nombre
                : $"{Encantamientos}, {nombre}";
        }

        public string VerEncantamientos()
        {
            if (string.IsNullOrWhiteSpace(Encantamientos))
                return "Sin Encantamientos";

            return $"Item encantado con: {Encantamientos}";
        }
    }
}