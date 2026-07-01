Pac-Man Back P5 - versión corregida

Incluye:
- Controllers con lógica CRUD explícita para todas las entidades.
- Controllers especiales para Auth, Usuarios, Salas, Partidas, Amigos y Skins.
- EntidadesTipadas T... para todas las entidades del dominio.
- InterfacesLN para todas las entidades.
- Implementaciones LN con lógica usando VentasContext y AutoMapper.
- AutoMapperProfile con todos los mapeos.
- Program.cs con Swagger, CORS, DbContext y registro de servicios LN.

Antes de ejecutar:
1. Revisar appsettings.json y confirmar Server=Fabian0308\SQLEXPRESS y Database=Pac_ManDB.
2. Establecer PacMan.API como proyecto de inicio.
3. Ejecutar y abrir Swagger.


ACTUALIZACIÓN DTOs:
- Se separaron los DTOs en archivos individuales dentro de PacMan.API/DTOs.
- Ya no queda un CrudDTOs.cs gigante; cada DTO tiene su propio archivo.
- Los controllers mantienen lógica real y usan DTOs para no exponer entidades completas.
