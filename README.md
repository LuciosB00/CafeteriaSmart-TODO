# Cafetería Smart — Práctica con TODOs (Consola C# .NET 8)

**Patrones:** Singleton, Factory, Strategy, Observer  
**Trabajo en clase (2 hs) — Grupos de 2–3**

## Tareas a realizar
1. **Singleton (AppConfig)**: leer por consola y **validar** `HappyHour` (true/false) y `DescuentoGlobal` (0..1).  
2. **Factory**: agregar **una nueva bebida** (ej. Capuccino) con precios por `S/M/L` y registrarla en `BebidaFactory`.  
3. **Strategy**: crear **SocioStrategy** (15% off) y permitir seleccionarla por consola.  
4. **Observer**: crear **PantallaCocinaObserver** (muestra solo cuando el estado es `Preparando`) y suscribirlo.  
5. **UX/Robustez**: validar entradas (reintentos) e imprimir **resumen final** (bebida, tamaño, estrategia, precio).

> Todos los puntos están marcados en el código con `// TODO-#` para guiar el trabajo.

## Cómo correr
```bash
dotnet run
```

## Patrones ya ejemplificados
- Singleton en `Core/AppConfig.cs`
- Factory en `Factory/BebidaFactory.cs`
- Strategy en `Pricing/` (normal/happy/2x1)
- Observer en `Core/Pedido.cs` + `Core/Observers/`

¡Éxitos!
