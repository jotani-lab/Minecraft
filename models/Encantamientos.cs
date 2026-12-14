using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace models
{
    public abstract class EncantamientoBase
    {
        public abstract void Encantar(IItem item);

        public abstract void StatAgregado(string Stat);

    }

    public class EncantarPrincipal : EncantamientoBase
    {
        private string nombreEncantamiento = "Sin nombre";
        public override void Encantar(Item item)
        {
            Console.WriteLine($"{item.Nombre} encantado con {nombreEncantamiento} exitosamente.");
            item.Nombre = $"{item.Nombre} encantado";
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

    public class IrrompibleIII : EncantarDecorator, IItem
    {
        protected override string nombreEncantamiento => "Irrompible III";     
        protected override string stat => "+100 de durabilidad";        
   
        public IrrompibleIII(EncantamientoBase encantamiento) : base(encantamiento) {}
        public override void Encantar(Item item)
        {
            base.Encantar(item);
        }
        public override void StatAgregado(string Stat)
        {
            base.StatAgregado(Stat);
        }
        item = new Item();
        IItem itemEncatado = new IrrompibleIII(item);
        IItem itemEncatado2 = new LuckyIII(itemEncantado);
        }
        public interface IItem
        {
            public string ModificarStats();
            public void Encantar();
            public void Encantamietos();
        }
}


