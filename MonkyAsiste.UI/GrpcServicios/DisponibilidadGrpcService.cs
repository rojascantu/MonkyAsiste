using Grpc.Core;
using MonkyAsiste.UI.Contratos;
using MonkyAsiste.UI.Models;
using System.Globalization;

namespace MonkyAsiste.UI.GrpcServicios
{
    // SERVIDOR gRPC: HEREDA DE LA CLASE BASE QUE GENERA EL ARCHIVO .proto
    // REUTILIZA LOS MISMOS Model QUE USA LA WEB API (Model -> Service -> Repository -> SP)
    public class DisponibilidadGrpcService : Disponibilidad.DisponibilidadBase
    {
        private readonly EmpleadoModel empleadoModel;
        private readonly VehiculoModel vehiculoModel;
        public DisponibilidadGrpcService(EmpleadoModel empleadoModel, VehiculoModel vehiculoModel)
        {
            this.empleadoModel = empleadoModel;
            this.vehiculoModel = vehiculoModel;
        }

        // EL NOMBRE "Consultar" LO FIJA EL .proto (NO SE PUEDE ESCRIBIR EN MINUSCULA)
        public override Task<DisponibilidadReply> Consultar(ConsultaRequest request, ServerCallContext context)
        {
            // VALIDACIONES: SE RESPONDE InvalidArgument (EL "400" DE gRPC)
            DateTime fecha;
            if (!DateTime.TryParseExact(request.Fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Indique la fecha con el formato aaaa-mm-dd."));

            TimeSpan hora;
            if (!TimeSpan.TryParseExact(request.Hora, @"hh\:mm", CultureInfo.InvariantCulture, out hora))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Indique la hora con el formato HH:mm."));

            if (request.DuracionMin < 15 || request.DuracionMin > 720)
                throw new RpcException(new Status(StatusCode.InvalidArgument, "La duración debe estar entre 15 y 720 minutos."));
            if (request.Pasajeros < 1 || request.Pasajeros > 11)
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Los pasajeros deben ser entre 1 y 11."));

            int? excluir = request.ExcluirReservaId > 0 ? request.ExcluirReservaId : (int?)null;

            DisponibilidadReply reply = new DisponibilidadReply();
            foreach (var c in empleadoModel.conductoresDisponibles(fecha, hora, request.DuracionMin, excluir))
            {
                ConductorMsg m = new ConductorMsg();
                m.EmpleadoId = c.EmpleadoID;
                m.Nombres = c.Nombres;
                m.Apellidos = c.Apellidos;
                m.Telefono = c.Telefono;
                m.Licencia = c.Licencia;
                reply.Conductores.Add(m);
            }
            foreach (var v in vehiculoModel.vehiculosDisponibles(fecha, hora, request.DuracionMin,
                                request.Silla, request.Rampa, request.Pasajeros, excluir))
            {
                VehiculoMsg m = new VehiculoMsg();
                m.VehiculoId = v.VehiculoID;
                m.Placa = v.Placa;
                m.Marca = v.Marca;
                m.Modelo = v.Modelo;
                m.Anio = v.Anio;
                m.Capacidad = v.Capacidad;
                m.AdaptadoSillaRuedas = v.AdaptadoSillaRuedas;
                m.TieneRampa = v.TieneRampa;
                m.TieneAnclajes = v.TieneAnclajes;
                reply.Vehiculos.Add(m);
            }
            return Task.FromResult(reply);
        }
    }
}
