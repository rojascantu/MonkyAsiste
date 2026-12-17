using Grpc.Core;
using Grpc.Core.Interceptors;

namespace MonkyAsiste.UI.GrpcServicios
{
    // Solo deja pasar las llamadas que traen la clave correcta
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
