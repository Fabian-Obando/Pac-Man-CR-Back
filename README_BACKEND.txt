# Pac-Man-Back-P5

Back-End del proyecto Pac-Man Multijugador.

## Incluye
- API ASP.NET Core con Swagger.
- Conexión a SQL Server mediante `appsettings.json`.
- `VentasContext` limpio, sin cadena de conexión quemada.
- CORS configurado para Angular/Ionic.
- Controllers principales con lógica especial: Auth, Usuarios, Salas, Partidas, Amigos y Skins.
- Controllers CRUD para las demás entidades del modelo.

## Antes de ejecutar
Revisar `PacMan.API/appsettings.json` y confirmar que el servidor SQL sea correcto:

```json
"PacManConnection": "Server=Fabian0308\SQLEXPRESS;Database=Pac_ManDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;"
```

Si se usa usuario y contraseña de SQL Server, cambiarlo por:

```json
"PacManConnection": "Server=Fabian0308\SQLEXPRESS;Database=Pac_ManDB;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True;Encrypt=False;"
```

## Ejecución
1. Abrir la solución en Visual Studio.
2. Establecer `PacMan.API` como proyecto de inicio.
3. Ejecutar.
4. Swagger abre automáticamente en `/swagger`.
