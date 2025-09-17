using System;

namespace CafeteriaSmart.Core.Observers
{
    public class PantallaClienteObserver : IPedidoObserver
    {
        public void Notificar(Pedido p)
        {
            if (p.Estado == EstadoPedido.Listo)
                Console.WriteLine($"[CLIENTE] Tu {p.Bebida.Descripcion()} está listo para retirar.");
        }
    }
}
