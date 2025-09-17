namespace CafeteriaSmart.Domain
{
    public class Cafe : Bebida
    {
        public Cafe(string t) : base(t) { }
        public override string Nombre => "Café";
        public override decimal PrecioBase() => Tamano switch { "S" => 1200, "M" => 1500, "L" => 1800, _ => 0 };
    }
}
