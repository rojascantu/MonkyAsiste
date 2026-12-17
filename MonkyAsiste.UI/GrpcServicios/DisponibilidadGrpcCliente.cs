using Grpc.Core;
using MonkyAsiste.Domain.Entities;
using MonkyAsiste.UI.Contratos;
using MonkyAsiste.UI.Models;

namespace MonkyAsiste.UI.GrpcServicios
{
    public class DisponibilidadResultado
    {
        public List<Empleado> Conductores { get; set; } = new List<Empleado>();
        public List<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
        public string Error { get; set; } = "";
    }

    // Pide la disponibilidad; el modo "Directo" sirve de respaldo si el hosting no soporta gRPC
    public class DisponibilidadGrpcCliente
    {
        private readonly Disponibilidad.DisponibilidadClient cliente;
        private readonly string clave;
        private readonly string modo;
        private readonly EmpleadoModel empleadoModel;
        private readonly VehiculoModel vehiculoModel;
        public DisponibilidadGrpcCliente(Disponibilidad.DisponibilidadClient cliente, IConfiguration config,
                                         EmpleadoModel empleadoModel, VehiculoModel vehiculoModel)
        {
            this.cliente = cliente;
            this.empleadoModel = empleadoModel;
            this.vehiculoModel = vehiculoModel;
            clave = config["Grpc:ClaveApi"] ?? "";
            modo = config["Grpc:Modo"] ?? "Red";
        }

        public DisponibilidadResultado consultar(DateTime fecha, TimeSpan hora, int duracionMin,
                                                 bool silla, bool rampa, int pasajeros, int? excluirReservaID)
        {
            DisponibilidadResultado res = new DisponibilidadResultado();

            if (modo == "Directo")
            {
                res.Conductores = empleadoModel.conductoresDisponibles(fecha, hora, duracionMin, excluirReservaID);
                res.Vehiculos = vehiculoModel.vehiculosDisponibles(fecha, hora, duracionMin, silla, rampa, pasajeros, excluirReservaID);
                return res;
            }

            ConsultaRequest req = new ConsultaRequest();
            req.Fecha = fecha.ToString("yyyy-MM-dd");
            req.Hora = hora.ToString(@"hh\:mm");
            req.DuracionMin = duracionMin;
            req.Silla = silla;
            req.Rampa = rampa;
            req.Pasajeros = pasajeros;
            req.ExcluirReservaId = excluirReservaID ?? 0;

            Metadata cabeceras = new Metadata();
            cabeceras.Add("x-api-key", clave);

            try
            {
                DisponibilidadReply reply = cliente.Consultar(req, cabeceras, deadline: DateTime.UtcNow.AddSeconds(10));

                foreach (var c in reply.Conductores)
                {
                    Empleado e = new Empleado();
                    e.EmpleadoID = c.EmpleadoId;
                    e.Nombres = c.Nombres;
                    e.Apellidos = c.Apellidos;
                    e.Telefono = c.Telefono;
                    e.Licencia = c.Licencia;
                    res.Conductores.Add(e);
                }
                foreach (var v in reply.Vehiculos)
                {
                    Vehiculo x = new Vehiculo();
                    x.VehiculoID = v.VehiculoId;
                    x.Placa = v.Placa;
                    x.Marca = v.Marca;
                    x.Modelo = v.Modelo;
                    x.Anio = v.Anio;
                    x.Capacidad = v.Capacidad;
                    x.AdaptadoSillaRuedas = v.AdaptadoSillaRuedas;
                    x.TieneRampa = v.TieneRampa;
                    x.TieneAnclajes = v.TieneAnclajes;
                    res.Vehiculos.Add(x);
                }
            }
            catch (RpcException ex)
            {
                res.Error = "No se pudo consultar la disponibilidad. Intente nuevamente en unos minutos.";
            }
            return res;
        }
    }
}
