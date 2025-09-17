using CafeteriaSmart.Core;
using CafeteriaSmart.Domain;

namespace CafeteriaSmart.Pricing
{
    public class HappyHourStrategy : IPrecioStrategy
    {
        public string Nombre => "Happy Hour";

        public decimal CalcularPrecio(Bebida bebida)
        {
            // lógica de happy hour
            return bebida.PrecioBase() * 0.8m;
        }
    }
}
