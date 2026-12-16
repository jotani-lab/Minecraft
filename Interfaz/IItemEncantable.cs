using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using models;

namespace Minecraft.Interfaz
{
    public interface IItemEncantable
    {
        public string ModificarStats();
        public string VerEncantamientos();
        public void AgregarEncantamiento(string nombre, string stat);
    }
}