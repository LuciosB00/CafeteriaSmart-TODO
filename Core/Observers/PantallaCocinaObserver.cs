using System;

namespace CafeteriaSmart.Core.Observers
{
    public class PantallaCocinaObserver : IPedidoObserver
    {
        public void Notificar(Pedido p)
        {
            if (p.Estado == EstadoPedido.Preparando)
            {
                Console.WriteLine($"[COCINA] {p.Bebida.Descripcion()} - > {p.Estado}.");
            }
        }
    }
}
