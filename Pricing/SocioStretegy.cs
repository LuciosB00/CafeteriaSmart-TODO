using CafeteriaSmart.Domain;

namespace CafeteriaSmart.Pricing
{
    public class SocioStrategy : IPrecioStrategy
    {
        public string Nombre => "Socio";

        public decimal CalcularPrecio(Bebida bebida)
        {
            // lógica de socio
            return bebida.PrecioBase() * 0.7m;
        }
    }
}
