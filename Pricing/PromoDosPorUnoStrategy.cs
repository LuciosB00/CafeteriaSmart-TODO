using CafeteriaSmart.Core;
using CafeteriaSmart.Domain;

namespace CafeteriaSmart.Pricing
{
    public class PromoDosPorUnoStrategy : IPrecioStrategy
    {
        public string Nombre => "Promo 2x1";

        public decimal CalcularPrecio(Bebida bebida)
        {
            // lógica de 2x1
            return bebida.PrecioBase() / 2;
        }
    }
}
