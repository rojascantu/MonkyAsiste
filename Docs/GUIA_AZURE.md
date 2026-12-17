z# MonkyAsiste - Guia de despliegue en Azure (Paso 13)

Recursos: 1 Grupo de recursos + 1 Azure SQL (servidor + base MonkyAsisteBD) + 1 App Service (Linux, .NET 10).
Usa la misma region para todo (la que tu suscripcion permita; si da error de region, elige otra de la lista).

## 1. Grupo de recursos
Portal > Grupos de recursos > Crear > nombre `rg-monkyasiste`.

## 2. Azure SQL Database
1. Crear recurso > Azure SQL > SQL Database (base unica) > Crear.
2. Base de datos: `MonkyAsisteBD`. Servidor: Crear nuevo (nombre unico, ej. `monkyasiste-sql-diego`),
   autenticacion SQL, usuario `monkyadmin` y una clave fuerte (guardala; NO va en el codigo).
3. Computo: la opcion mas barata (Basic / oferta gratuita / serverless segun tu suscripcion).
4. Redes: "Permitir que los servicios de Azure accedan al servidor" = SI y "Agregar IP de cliente actual" = SI.
5. Crear. Luego, en el servidor > Redes, confirma esas dos reglas.

## 3. Cargar la base
1. Abre Azure Data Studio o SSMS y conecta: servidor `monkyasiste-sql-diego.database.windows.net`,
   SQL Login, usuario/clave del paso 2, **Base de datos: MonkyAsisteBD**.
2. Abre `Database/MonkyAsiste_Azure.sql` (NO el MonkyAsiste_BD.sql) y ejecutalo completo.
3. Comprueba: `SELECT COUNT(*) FROM Usuario;` debe dar 4.
4. Ejecuta, en este orden, los scripts de las fases nuevas (cada uno se puede repetir sin problema):
   `Database/Fase2_ReservaWeb.sql`, `Database/Fase7_HoraLima.sql`, `Database/Fase8_ChatWeb.sql` y `Database/Fase9_PerfilConductor.sql`.

## 4. App Service
1. Crear recurso > Aplicacion web.
2. Nombre unico (ej. `monkyasiste-diego` -> https://monkyasiste-diego.azurewebsites.net),
   Publicar: Codigo, Pila: .NET 10, SO: **Linux**, misma region, plan (Basic B1 o el que permita tu suscripcion).
3. Crear.

## 5. Configuracion (Configuracion / Variables de entorno)
**Cadenas de conexion** > Agregar:
- Nombre: `MiConexion`
- Valor: `Server=tcp:monkyasiste-sql-diego.database.windows.net,1433;Initial Catalog=MonkyAsisteBD;User ID=monkyadmin;Password=TU_CLAVE;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;`
- Tipo: `SQLAzure`

**Configuracion de la aplicacion** > Agregar:
- `Contacto__WhatsApp` = `51913533961`   (boton de WhatsApp de la landing)
- `Grpc__ClaveApi` = una clave nueva (distinta a la del repositorio)
- `Grpc__Modo` = `Directo`   (ver nota gRPC abajo)
- `Grpc__Url` = `https://monkyasiste-diego.azurewebsites.net`

**Configuracion general**:
- Web sockets = **Activado** (para SignalR)
- Solo HTTPS = Si

Guardar y reiniciar.

## 6. Publicar el codigo (Visual Studio)
1. Clic derecho en el proyecto **MonkyAsiste.UI** > Publicar > Azure > Azure App Service (Linux) > elige tu app.
2. Publicar. Al terminar abre https://TU-APP.azurewebsites.net

(Alternativa: `dotnet publish MonkyAsiste.UI -c Release -o publicar`, comprimir la carpeta en .zip y
App Service > Centro de implementacion / Herramientas avanzadas > Zip Deploy.)

## 7. Pruebas desde Internet
1. Login con admin@monkyasiste.pe / asesor@monkyasiste.pe / conductor1@monkyasiste.pe (clave Monky2026*).
2. Asesor: Nueva reserva > Confirmar > Asignar (los combos cargan).
3. Dos navegadores (uno en incognito): toast y chat en tiempo real (punto verde).
4. API: `https://TU-APP.azurewebsites.net/cliente/index.html` (mismo sitio: no necesita CORS) o MonkyAsiste.http con @host de Azure.
5. Landing (sin sesion): reserva web, chat con asesor, preguntas frecuentes y boton de WhatsApp.
   Panel interno > "Historial chat web": deben aparecer los chats guardados en la BD.
6. Registra capturas: recursos en el portal, URL publica, login, panel, toast/chat, consulta SQL en Azure.

## Nota gRPC en Azure (opcional)
Con `Grpc__Modo = Directo` el Detalle del asesor consulta sin gRPC y todo funciona en cualquier plan.
Para probar gRPC real en Azure (segun la documentacion de App Service para gRPC):
- App Service en **Linux**, Configuracion general: **Version HTTP = 2.0** y **Proxy HTTP 2.0 = gRPC only**.
- Configuracion de la aplicacion: `HTTP20_ONLY_PORT` = `8585`.
- Luego `Grpc__Modo` = `Red`. Si el Detalle muestra "Unavailable" o ves 502, vuelve a `Directo`:
  algunos planes economicos no incluyen el proxy HTTP/2.
La demostracion de gRPC (grpcurl + Detalle) se puede hacer en local.
