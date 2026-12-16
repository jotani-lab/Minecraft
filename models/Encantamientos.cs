using Minecraft.Interfaz;

namespace models
{
    public abstract class EncantamientoBase : IItemEncantable
    {
        public abstract void Encantar();

        public abstract string ModificarStats();

        public abstract string VerEncantamientos();

        public abstract void AgregarEncantamiento(string nombre, string stat);
    }

    public class EncantarPrincipal : EncantamientoBase
    {
        protected string nombreEncantamiento = "Sin nombre";
        protected string statAgregado = "+0 Daño";

        protected IItemEncantable item;
        public EncantarPrincipal(IItemEncantable item)
        {
            this.item = item;
        }

        public override void Encantar()
        {
            item.AgregarEncantamiento(nombreEncantamiento, statAgregado);
        }

        public override string ModificarStats() => item.ModificarStats();

        public override string VerEncantamientos() => item.VerEncantamientos();

        public override void AgregarEncantamiento(string nombre, string stat) =>
            item.AgregarEncantamiento(nombre, stat);
    }

    public class IrrompibleIII : EncantarPrincipal
    {
        public IrrompibleIII(IItemEncantable item) : base(item)
        {
            nombreEncantamiento = "Irrompible III";
            statAgregado = "+100 Durabilidad";
        }

    }

    public class AfiladoV : EncantarPrincipal
    {

        public AfiladoV(IItemEncantable item) : base(item)
        {
            nombreEncantamiento = "Afilado V";
            statAgregado = "+3 Daño";
        }

    }
}


