using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Minecraft.Interfaz;
using models;

namespace Minecraft.models
{
    public class ItemEncantable : Item, IItemEncantable
    {

        public string Stats {get; set;} = "";
        public List<string>? Encantamientos {get; set;}

        public ItemEncantable(string nombre, int maxStack) : base(nombre, maxStack)
        {
            Nombre = nombre;
            MaxStack = maxStack;
        }

        public string ModificarStats()
        {
            throw new NotImplementedException();
        }

        public List<string> VerEncantamientos()
        {
            if(VerEncantamientos().Count == 0)
                Console.WriteLine("Sin encantamientos");
            foreach(var encantamiento in VerEncantamientos())
            {
                Console.WriteLine(encantamiento);
            }
            
        }
    }
}