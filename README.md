# MonkyAsiste

Sistema web de movilidad asistida en Lima para adultos mayores y personas con movilidad reducida.
Permite registrar reservas, asignar conductor y vehículo adecuados y hacer seguimiento del servicio.

## Funciones

| Usuario | Qué puede hacer |
|---|---|
| Visitante / pasajero | Solicitar una reserva, chatear con un asesor y consultar su reserva |
| Asesor | Crear, confirmar, asignar y cancelar reservas; avisar por WhatsApp |
| Conductor | Completar su perfil, ver sus servicios, iniciarlos y finalizarlos |
| Administrador | Gestionar personal y vehículos; revisar reservas e historial |

## Tecnologías

- ASP.NET Core MVC (.NET 10) y SQL Server con procedimientos almacenados
- SignalR (chat y avisos en tiempo real), gRPC (disponibilidad) y API REST
- OpenStreetMap para calcular la duración de los viajes

## Estructura

- `MonkyAsiste.Domain`: entidades e interfaces
- `MonkyAsiste.Application`: reglas y validaciones
- `MonkyAsiste.Infrastructure`: acceso a la base de datos
- `MonkyAsiste.UI`: páginas, API y tiempo real
- `Database`: script de la base de datos

## Cómo ejecutarlo

1. Ejecute `Database/MonkyAsiste.sql` en SQL Server. **Si la base ya existe, se borra y se crea de nuevo.**
2. Abra `MonkyAsiste.sln` y revise la cadena `MiConexion` en `appsettings.json`.
3. Ejecute con el perfil `https`.

