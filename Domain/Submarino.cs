namespace CafeteriaSmart.Domain
{
    public class Submarino : Bebida
    {
        public Submarino(string t) : base(t) { }
        public override string Nombre => "Submarino";
        public override decimal PrecioBase() => Tamano switch { "S" => 1300, "M" => 1600, "L" => 1900, _ => 0 };
    }
}