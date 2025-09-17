namespace CafeteriaSmart.Domain
{
    public class Te : Bebida
    {
        public Te(string t) : base(t) { }
        public override string Nombre => "Té";
        public override decimal PrecioBase() => Tamano switch { "S" => 900, "M" => 1100, "L" => 1300, _ => 0 };
    }
}
