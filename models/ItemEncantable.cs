using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using Minecraft.Interfaz;
using models;

namespace Minecraft.models
{
    public class ItemEncantable : Item, IItemEncantable
    {

        public string Stats {get; set;}
        public string Encantamientos {get; set;} = "";

        public ItemEncantable(string nombre, int maxStack) : base(nombre, maxStack)
        {
            Nombre = nombre;
            MaxStack = maxStack;
        }

        public string ModificarStats() => $"Stats: {Stats}";

        public string VerEncantamientos()
        {
            if(string.IsNullOrWhiteSpace(Encantamientos))
                return "Sin Encantamientos";
            else
                return "Item encantado con: ";

        }
    }
}