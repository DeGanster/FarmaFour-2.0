# Upgrade Options — Farmafour

Assessment: 1 proyecto (Farmafour.csproj), net6.0 → net10.0, 2 paquetes EF Core por actualizar, 1 cambio de comportamiento de API, sin paquetes incompatibles.

## Strategy

### Upgrade Strategy
Solución de proyecto único — la estrategia All-at-Once es la más adecuada (sin grafo de dependencias que gestionar).

| Valor | Descripción |
|-------|-------------|
| **All-at-Once** (selected) | Actualiza todos los proyectos de forma simultánea en un único pase atómico. El enfoque más rápido; sin sobrecarga de multi-targeting. |
| Top-Down | Actualiza primero las aplicaciones de punto de entrada, con multi-targeting temporal en las librerías para mantener la solución compilable. Recomendado para soluciones de 15+ proyectos o con dependencias profundas. |
