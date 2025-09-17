using CafeteriaSmart.Domain;
namespace CafeteriaSmart.Pricing
{
    public interface IPrecioStrategy
    {
        decimal CalcularPrecio(Bebida bebida);
        string Nombre { get; }
    }
}
