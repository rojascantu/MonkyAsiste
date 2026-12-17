using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using MonkyAsiste.Application.Services;
using MonkyAsiste.Domain.Interfaces;
using MonkyAsiste.Infrastructure.Persistence;
using MonkyAsiste.Infrastructure.Repositories;
using MonkyAsiste.UI.Contratos;
using MonkyAsiste.UI.GrpcServicios;
using MonkyAsiste.UI.Hubs;
using MonkyAsiste.UI.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ChatWebArchivo>();      // HISTORIAL DEL CHAT WEB EN LA BD
builder.Services.AddHostedService<ChatWebCierre>();   // CIERRA LOS CHATS WEB INACTIVOS

// ANTI SPAM DEL FORMULARIO PUBLICO: MAXIMO 5 ENVIOS CADA 10 MINUTOS POR IP
builder.Services.AddRateLimiter(opts =>
{
    opts.RejectionStatusCode = 429;
    opts.AddPolicy("reservaWeb", ctx =>
    {
        // EN AZURE LA IP DEL VISITANTE LLEGA EN X-Forwarded-For (ULTIMO VALOR, A VECES CON PUERTO)
        string ip = ctx.Request.Headers["X-Forwarded-For"].ToString().Split(',').Last().Trim();
        if (System.Net.IPEndPoint.TryParse(ip, out var punto)) ip = punto.Address.ToString();
        else ip = ctx.Connection.RemoteIpAddress?.ToString() ?? "";
        return System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(ip, _ =>
            new System.Threading.RateLimiting.FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(10) });
    });

    // LOGIN: MAXIMO 10 INTENTOS CADA 5 MINUTOS POR IP
    opts.AddPolicy("login", ctx =>
    {
        string ip = ctx.Request.Headers["X-Forwarded-For"].ToString().Split(',').Last().Trim();
        if (System.Net.IPEndPoint.TryParse(ip, out var punto)) ip = punto.Address.ToString();
        else ip = ctx.Connection.RemoteIpAddress?.ToString() ?? "";
        return System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter("login-" + ip, _ =>
            new System.Threading.RateLimiting.FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(5) });
    });

    // CONSULTA PUBLICA DE RESERVA: MAXIMO 30 CONSULTAS CADA 10 MINUTOS POR IP (EVITA ADIVINAR TELEFONOS)
    opts.AddPolicy("consultaWeb", ctx =>
    {
        string ip = ctx.Request.Headers["X-Forwarded-For"].ToString().Split(',').Last().Trim();
        if (System.Net.IPEndPoint.TryParse(ip, out var punto)) ip = punto.Address.ToString();
        else ip = ctx.Connection.RemoteIpAddress?.ToString() ?? "";
        return System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter("consulta-" + ip, _ =>
            new System.Threading.RateLimiting.FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes(10) });
    });
});

// AUTENTICACION POR COOKIE
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opts =>
    {
        opts.LoginPath = "/Seguridad/Login";                 // si no ha iniciado sesion
        opts.AccessDeniedPath = "/Seguridad/AccesoDenegado"; // si su rol no tiene permiso
        opts.ExpireTimeSpan = TimeSpan.FromMinutes(20);      // la sesion vence si no se usa la app
        opts.SlidingExpiration = true;                       // se renueva mientras use el sistema

        // La consulta automatica de notificaciones no cuenta como uso (si no, la sesion nunca venceria)
        opts.Events.OnCheckSlidingExpiration = ctx =>
        {
            if (ctx.Request.Path.StartsWithSegments("/Notificaciones/Resumen"))
                ctx.ShouldRenew = false;
            return Task.CompletedTask;
        };

        // EN LA API NO SE REDIRIGE A LA PAGINA DE LOGIN: SE RESPONDE 401 (sin sesion) O 403 (sin permiso)
        opts.Events.OnRedirectToLogin = ctx =>
        {
            if (ctx.Request.Path.StartsWithSegments("/monky/api") || ctx.Request.Path.StartsWithSegments("/monkyHub"))
                ctx.Response.StatusCode = 401;
            else
                ctx.Response.Redirect(ctx.RedirectUri);
            return Task.CompletedTask;
        };
        opts.Events.OnRedirectToAccessDenied = ctx =>
        {
            if (ctx.Request.Path.StartsWithSegments("/monky/api"))
                ctx.Response.StatusCode = 403;
            else
                ctx.Response.Redirect(ctx.RedirectUri);
            return Task.CompletedTask;
        };
    });

// CORS: SOLO LOS ORIGENES DEL appsettings.json PUEDEN LLAMAR A LA API DESDE OTRO SITIO
string[] origenes = builder.Configuration.GetSection("Cors:Origenes").Get<string[]>() ?? new string[0];
builder.Services.AddCors(opts =>
{
    opts.AddPolicy("ClientesApi", policy =>
        policy.WithOrigins(origenes)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());   // PERMITE ENVIAR LA COOKIE DE SESION
});

// SignalR: COMUNICACION EN TIEMPO REAL (NOTIFICACIONES Y CHAT)
builder.Services.AddSignalR();
builder.Services.AddScoped<NotificadorTiempoReal>();

// gRPC SERVIDOR: SE ACTIVA gRPC Y SE PROTEGE CON LA CLAVE DE API (INTERCEPTOR)
builder.Services.AddGrpc(opts => opts.Interceptors.Add<ClaveApiInterceptor>());
if (builder.Environment.IsDevelopment())
    builder.Services.AddGrpcReflection();   // SOLO EN DESARROLLO: PERMITE PROBAR CON grpcurl SIN EL .proto

// gRPC CLIENTE: LA WEB (Asesor) LLAMA AL SERVICIO POR RED USANDO LA URL DE appsettings (Grpc:Url)
var clienteGrpc = builder.Services.AddGrpcClient<Disponibilidad.DisponibilidadClient>(opts =>
{
    opts.Address = new Uri(builder.Configuration["Grpc:Url"] ?? "https://localhost:7180");
});
if (builder.Environment.IsDevelopment())
{
    // EN DESARROLLO SE ACEPTA EL CERTIFICADO DE PRUEBA (EVITA EL ERROR DE CERTIFICADO)
    clienteGrpc.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    });
}
builder.Services.AddScoped<DisponibilidadGrpcCliente>();

// INYECCION DE DEPENDENCIAS: se registra cada clase que otra va a pedir por su constructor
builder.Services.AddScoped<AppDbContext>();
builder.Services.AddScoped<IRol, RolRepository>();
builder.Services.AddScoped<IUsuario, UsuarioRepository>();
builder.Services.AddScoped<IEmpleado, EmpleadoRepository>();
builder.Services.AddScoped<IVehiculo, VehiculoRepository>();
builder.Services.AddScoped<IReserva, ReservaRepository>();
builder.Services.AddScoped<IPerfilConductor, PerfilConductorRepository>();
builder.Services.AddScoped<IHistorial, HistorialRepository>();
builder.Services.AddScoped<IRolService, RolService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IEmpleadoService, EmpleadoService>();
builder.Services.AddScoped<IVehiculoService, VehiculoService>();
builder.Services.AddScoped<IReservaService, ReservaService>();
builder.Services.AddScoped<IPerfilConductorService, PerfilConductorService>();
builder.Services.AddScoped<IHistorialService, HistorialService>();
builder.Services.AddScoped<RolModel>();
builder.Services.AddScoped<UsuarioModel>();
builder.Services.AddScoped<EmpleadoModel>();
builder.Services.AddScoped<VehiculoModel>();
builder.Services.AddScoped<ReservaModel>();
builder.Services.AddScoped<PerfilConductorModel>();
builder.Services.AddScoped<HistorialModel>();

var app = builder.Build();

// CALENTAR LA BD AL INICIAR: SI AZURE SQL ESTABA PAUSADA SE DESPIERTA MIENTRAS CARGA LA PAGINA (NO BLOQUEA EL ARRANQUE)
_ = Task.Run(() =>
{
    try { using var conexion = new AppDbContext(app.Configuration).getConexion(); }
    catch { /* SI FALLA, EL PRIMER USO LO VOLVERA A INTENTAR */ }
});

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseCors("ClientesApi"); // ENTRE UseRouting Y UseAuthentication
app.UseAuthentication(); // QUIEN ERES (siempre antes de UseAuthorization)
app.UseAuthorization();  // QUE PUEDES HACER

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ENDPOINT DEL HUB (EL NAVEGADOR SE CONECTA A /monkyHub)
app.MapHub<MonkyHub>("/monkyHub");
app.MapHub<ChatWebHub>("/chatWebHub");   // CHAT PUBLICO DE LA LANDING

// ENDPOINTS gRPC
app.MapGrpcService<DisponibilidadGrpcService>();
if (app.Environment.IsDevelopment())
    app.MapGrpcReflectionService();

app.Run();
