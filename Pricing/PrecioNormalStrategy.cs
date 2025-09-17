using CafeteriaSmart.Core;
using CafeteriaSmart.Domain;

namespace CafeteriaSmart.Pricing
{
    public class PrecioNormalStrategy : IPrecioStrategy
    {
        public string Nombre => "Normal";

        public decimal CalcularPrecio(Bebida bebida)
        {
            // lógica de precio normal
            return bebida.PrecioBase();
        }
    }
}
