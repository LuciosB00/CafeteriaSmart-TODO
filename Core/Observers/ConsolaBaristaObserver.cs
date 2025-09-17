using System;

namespace CafeteriaSmart.Core.Observers
{
    public class ConsolaBaristaObserver : IPedidoObserver
    {
        public void Notificar(Pedido p)
        {
            Console.WriteLine($"[BARISTA] {p.Bebida.Descripcion()} -> {p.Estado}");
        }
    }
}
