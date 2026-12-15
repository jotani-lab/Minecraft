using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Minecraft.Interfaz;
using Minecraft.models;

namespace models
{
    public abstract class EncantamientoBase : IItemEncantable
    {

        public abstract void Encantar(ItemEncantable item);

        public string ModificarStats()
        {
            throw new NotImplementedException();
        }

        public abstract void StatAgregado(string Stat);

        public void VerEncantamientos()
        {
            throw new NotImplementedException();
        }
    }

    public class EncantarPrincipal : EncantamientoBase
    {
        private string nombreEncantamiento = "Sin nombre";
        public override void Encantar(ItemEncantable item)
        {
            Console.WriteLine($"{item.Nombre} encantado con {nombreEncantamiento} exitosamente.");
            item.Nombre = $"{item.Nombre} encantado";
        }

        public override void Encantar(IItemEncantable item)
        {
            throw new NotImplementedException();
        }

        public override void StatAgregado(string Stat)
        {
            Console.WriteLine("Stat agregado: " + Stat);
        }
    }

    public abstract class EncantarDecorator : EncantamientoBase
    {
        private EncantamientoBase _base;
        public EncantarDecorator(EncantamientoBase encantamientoBase)
        {
            listaEncatamiento.agregar("encantarDecorator");
            _base = encantamientoBase;
        }
        protected abstract string nombreEncantamiento { get; }
        protected abstract string stat {get; }
        public override void Encantar(IItem item)
        {
            _base.Encantar(item);
        }

        public override void StatAgregado(string stat)
        {
            _base.StatAgregado(stat);
        }
    }

    public class IrrompibleIII : EncantarDecorator, ItemEncantable
    {
        protected override string nombreEncantamiento => "Irrompible III";
        protected override string stat => "+100 de durabilidad";

        public IrrompibleIII(EncantamientoBase encantamiento) : base(encantamiento)
        {
            
        }
        public override void Encantar(Item item)
        {
            base.Encantar(item);
        }
        public override void StatAgregado(string Stat)
        {
            base.StatAgregado(Stat);
        }
    }
}


