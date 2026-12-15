using models;

namespace Interfaz;

public interface IItem
{
    int Id { get; }
    string Nombre { get; set; }
    TipoItem Tipo { get; }
    int MaxStackSize { get; }
    string Stats { get; set; }
    string Encantamientos { get; set; }

    void MostrarStats();
    string ModificarStats();
    void Encantar();
    void MostrarEncantamientos();
}
