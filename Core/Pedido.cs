using CafeteriaSmart.Domain;

namespace CafeteriaSmart.Core
{
    public enum EstadoPedido { Tomado, Preparando, Listo }

    public class Pedido
    {
        private readonly List<IPedidoObserver> _subs = new();
        public Bebida Bebida { get; }
        public EstadoPedido Estado { get; private set; }

        public Pedido(Bebida b) => Bebida = b;

        public void Suscribir(IPedidoObserver o) => _subs.Add(o);
        public void Desuscribir(IPedidoObserver o) => _subs.Remove(o);

        public void CambiarEstado(EstadoPedido nuevo)
        {
            Estado = nuevo;
            foreach (var s in _subs) s.Notificar(this);
        }
    }
}
