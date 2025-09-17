using CafeteriaSmart.Domain;

namespace CafeteriaSmart.Factory
{
    public static class BebidaFactory
    {
        public static Bebida? Crear(string tipo, string tam)
        {
            // TODO-2c: validar 'tam' sea S/M/L (retornar null o normalizar)
            return tipo switch
            {
                "cafe"  => new Cafe(tam),
                "te"    => new Te(tam),
                "choco" => new Chocolate(tam),
                "capuccino" => new Capuccino(tam),
                "submarino" => new Submarino(tam),
                // TODO-6: registrar acá la NUEVA BEBIDA (p. ej., "capuccino" => new Capuccino(tam))
                _       => null
            };
        }
    }
}
