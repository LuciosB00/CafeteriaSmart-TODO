namespace CafeteriaSmart.Domain
{
    public abstract class Bebida
    {
        public string Tamano { get; }
        protected Bebida(string tamano) => Tamano = tamano;

        public abstract decimal PrecioBase(); // según tamaño
        public abstract string Nombre { get; }
        public string Descripcion() => $"{Nombre} {Tamano}";
    }
}
