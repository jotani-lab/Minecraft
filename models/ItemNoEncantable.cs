using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using models;

namespace Minecraft.models
{
    public class ItemNoEncantable : Item
    {
        public ItemNoEncantable(string nombre, int maxStack) : base(nombre, maxStack)
        {
            Nombre = nombre;
            MaxStack = maxStack;
        }
    }
}