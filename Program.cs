using System;
using CafeteriaSmart.Core;
using CafeteriaSmart.Domain;
using CafeteriaSmart.Factory;
using CafeteriaSmart.Pricing;
using CafeteriaSmart.Core.Observers;

namespace CafeteriaSmart
{
    class Program
    {
        static void Main()
        {
            // P A T R O N E S
            Console.WriteLine("=== Cafetería Smart ===");

            // 1) Configuración dinámica (Singleton)
            Console.Write("¿Es Happy Hour? (s/n): ");
            string hhInput = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
            AppConfig.Instance.HappyHour = (hhInput == "s" || hhInput == "si");

            decimal descuento = -1;
            while (descuento < 0 || descuento > 1)
            {
                Console.Write("Ingrese descuento global (0 a 1): ");
                string descInput = Console.ReadLine() ?? string.Empty;
                if (decimal.TryParse(descInput, out descuento) && descuento >= 0 && descuento <= 1)
                {
                    AppConfig.Instance.DescuentoGlobal = descuento;
                }
                else
                {
                    Console.WriteLine("Valor inválido. Intente nuevamente.");
                }
            }

            // 2) Pedir/validar bebida
            Bebida? bebida = null;
            while (bebida == null)
            {
                Console.Write("Bebida (cafe/te/chocolate/capuccino/submarino): ");
                var tipo = Console.ReadLine()?.Trim().ToLower();

                Console.Write("Tamaño (S/M/L): ");
                var tam = Console.ReadLine()?.Trim().ToUpper();

                bebida = BebidaFactory.Crear(tipo!, tam!);
                if (bebida == null)
                {
                    Console.WriteLine("❌ Tipo o tamaño inválidos. Intente nuevamente.\n");
                }
            }

            // 3) Seleccionar estrategia de precios
            IPrecioStrategy? strategy = null;
            while (strategy == null)
            {
                Console.Write("Estrategia (normal/happy/promo2x1/socio): ");
                var est = Console.ReadLine()?.Trim().ToLower();

                strategy = est switch
                {
                    "happy"    => new HappyHourStrategy(),
                    "promo2x1" => new PromoDosPorUnoStrategy(),
                    "socio"    => new SocioStrategy(),
                    "normal"   => new PrecioNormalStrategy(),
                    _ => null
                };

                if (strategy == null)
                {
                    Console.WriteLine("❌ Estrategia inválida. Intente nuevamente.\n");
                }
            }

            // Calcular precio
            var precio = strategy.CalcularPrecio(bebida);

            // 4) Crear pedido y suscribir observers
            var pedido = new Pedido(bebida);
            pedido.Suscribir(new ConsolaBaristaObserver());
            pedido.Suscribir(new PantallaClienteObserver());
            pedido.Suscribir(new PantallaCocinaObserver());

            pedido.CambiarEstado(EstadoPedido.Tomado);
            pedido.CambiarEstado(EstadoPedido.Preparando);
            pedido.CambiarEstado(EstadoPedido.Listo);

            // 5) Resumen final
            Console.WriteLine("\n=== RESUMEN DEL PEDIDO ===");
            Console.WriteLine($"Bebida:     {bebida.Descripcion()}");
            Console.WriteLine($"Estrategia: {strategy.Nombre}");
            Console.WriteLine($"HappyHour:  {AppConfig.Instance.HappyHour}");
            Console.WriteLine($"Desc.Global:{AppConfig.Instance.DescuentoGlobal:P0}");
            Console.WriteLine($"Precio:     ${precio}");

            Console.WriteLine("\nPresioná una tecla para salir...");
            Console.ReadKey();
        }
    }
}
