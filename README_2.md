# Cafetería Smart ☕

Trabajo práctico de **MSII — Patrones de Diseño**.

Aplicación de consola en C# (.NET 8) que gestiona pedidos de bebidas usando **Factory, Strategy, Observer y Singleton**.

## Patrones implementados
- **Factory** → creación de bebidas (`Café`, `Té`, `Chocolate`, `Capuccino`, `Submarino`).
- **Strategy** → cálculo de precios (`Normal`, `Happy Hour`, `Promo 2x1`, `Socio 15% off`).
- **Observer** → notificación de estados del pedido (`Barista`, `Cliente`, `Cocina`).
- **Singleton** → configuración dinámica (`HappyHour`, `DescuentoGlobal`).

## Casos de prueba sugeridos
1. Pedido normal (sin descuentos).
2. Pedido con **Happy Hour** activo.
3. Pedido con **SocioStrategy** + descuento global.
4. Pedido inválido (bebida/tamaño/estrategia incorrecta → validación).
5. Observadores: Cliente recibe aviso cuando está **Listo**, Cocina solo cuando está **Preparando**.
