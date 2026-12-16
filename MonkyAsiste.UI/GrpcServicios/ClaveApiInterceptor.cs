using Grpc.Core;
using Grpc.Core.Interceptors;

namespace MonkyAsiste.UI.GrpcServicios
{
    // PROTECCION SENCILLA: TODA LLAMADA gRPC DEBE TRAER LA CABECERA "x-api-key"
    // CON LA CLAVE DE appsettings.json (Grpc:ClaveApi). SI NO, SE RESPONDE Unauthenticated
    public class ClaveApiInterceptor : Interceptor
    {
        private readonly string clave;
        public ClaveApiInterceptor(IConfiguration config)
        {
            clave = config["Grpc:ClaveApi"] ?? "";
        }

        public override Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
            TRequest request, ServerCallContext context, UnaryServerMethod<TRequest, TResponse> continuation)
        {
            string? recibida = context.RequestHeaders.GetValue("x-api-key");
            if (clave == "" || recibida != clave)
                throw new RpcException(new Status(StatusCode.Unauthenticated, "Clave de API no válida."));
            return continuation(request, context);
        }
    }
}
