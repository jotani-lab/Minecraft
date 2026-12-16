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
        public abstract void Encantar();

        public abstract string ModificarStats();

        public abstract string VerEncantamientos();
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
            Item newItem = (Item) item;
            Console.WriteLine($"{newItem.Nombre} encantado con {nombreEncantamiento} exitosamente.");
            newItem.Nombre = $"{newItem.Nombre} encantado";
            
        }


        public override string ModificarStats()
        {
            return item.ModificarStats() + $" | {statAgregado}";
        }

        public override string VerEncantamientos()
        {
            return item.VerEncantamientos() + $" {nombreEncantamiento}";
        }
    }


    // TO DO

    public class IrrompibleIII : EncantarPrincipal
    {
        public IrrompibleIII(IItemEncantable item) : base(item)
        {
            nombreEncantamiento = "Irrompible III";
            statAgregado = "+100 Durabilidad";
        }

        public override void Encantar()
        {
            
            Item newItem = (Item) item;
            Console.WriteLine($"{newItem.Nombre} encantado con {nombreEncantamiento} exitosamente.");
            newItem.Nombre = $"{newItem.Nombre} encantado";
        }

        public override string ModificarStats()
        {
            return item.ModificarStats() + $" | {statAgregado}";
        }

        public override string VerEncantamientos()
        {
            return item.VerEncantamientos() + $" {nombreEncantamiento}";
        }
    }

    public class AfiladoV : EncantarPrincipal
    {

        public AfiladoV(IItemEncantable item) : base(item)
        {
            nombreEncantamiento = "Afilado V";
            statAgregado = "+3 Daño";
        }

        public override void Encantar()
        {
            Item newItem = (Item) item;
            Console.WriteLine($"{newItem.Nombre} encantado con {nombreEncantamiento} exitosamente.");
            newItem.Nombre = $"{newItem.Nombre} encantado";
        }

        public override string ModificarStats()
        {
            return item.ModificarStats() + $" | {statAgregado}";
        }

        public override string VerEncantamientos()
        {
            return item.VerEncantamientos() + $" {nombreEncantamiento}";
        }
    }
}


