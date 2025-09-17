namespace CafeteriaSmart.Domain
{
    public class Chocolate : Bebida
    {
        public Chocolate(string t) : base(t) { }
        public override string Nombre => "Chocolate";
        public override decimal PrecioBase() => Tamano switch { "S" => 1400, "M" => 1700, "L" => 2000, _ => 0 };
    }
}
