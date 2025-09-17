namespace CafeteriaSmart.Domain
{
    public class Capuccino : Bebida
    {
        public Capuccino(string t) : base(t) { }
        public override string Nombre => "Capuccino";
        public override decimal PrecioBase() => Tamano switch { "S" => 1600, "M" => 1900, "L" => 2200, _ => 0 };
    }
}