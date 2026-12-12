using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.Lectura;
using Tramos.Infrastructure;
using Tramos.WebAPI.OpenApi;

// Primera mitad: registrar en el contenedor lo que la aplicación usa.
var builder = WebApplication.CreateBuilder(args);

// La base: la cadena de conexión «Tramos» sale de la configuración (en desarrollo, de la variable de entorno
// ConnectionStrings__Tramos; nunca del repositorio). Program.cs no nombra el motor: lo elige AddInfrastructure.
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tramos"));

// Los números del JSON, sólo como números. Por omisión, ASP.NET Core también acepta "12.5" (texto) donde va un
// número, y el documento generado lo declara («number|string»). El contrato dice «number»: el código se ajusta al
// contrato. Se fija en los dos lugares: el de los controladores (lo que la API acepta) y el que lee el generador
// del documento (lo que la API declara).
builder.Services.AddControllers()                  // los controladores, con su validación
    .AddJsonOptions(o => o.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.AddProblemDetails();             // los errores, en formato ProblemDetails
builder.Services.AddScoped<AltaDeTramoHandler>();  // el caso de uso del alta, tal cual
builder.Services.AddScoped<ObtenerTramoPorIdHandler>(); // la consulta por Id, que devuelve el modelo de lectura

// El documento OpenAPI, generado desde el código. Los dos transformers agregan lo que el generador no sabe solo:
// el esquema de seguridad Bearer (documento) y, en cada operación que pide credencial, el requisito y su 401.
builder.Services.AddOpenApi(opciones =>
{
    opciones.AddDocumentTransformer<EsquemaBearer>();
    opciones.AddOperationTransformer<SeguridadDeCadaOperacion>();
});

// Quién llama: un token Bearer firmado. La clave, el emisor y la audiencia salen de la configuración (sección
// «Autenticacion»; en desarrollo, variables de entorno como Autenticacion__ClaveDeFirma), nunca del repositorio.
// Sin clave, ningún token es válido y toda operación protegida responde 401. Quién emite el token es otro tema.
var autenticacion = builder.Configuration.GetSection("Autenticacion");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        var clave = autenticacion["ClaveDeFirma"];
        opciones.MapInboundClaims = false;
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = autenticacion["Emisor"],
            ValidAudience = autenticacion["Audiencia"],
            IssuerSigningKey = string.IsNullOrEmpty(clave) ? null : new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)),
            ClockSkew = TimeSpan.Zero,
        };
    });

// Toda operación pide credencial salvo la que se marca pública a propósito (AllowAnonymous). Es la fila «Sin
// identificar → 401» de la matriz nivel × operación del caso. Los niveles 1 y 2 (403) todavía no están.
builder.Services.AddAuthorization(opciones =>
    opciones.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

// Segunda mitad: armar el pipeline que recorre cada pedido.
var app = builder.Build();

app.UseExceptionHandler();   // una excepción que nadie capturó sale como 500, en ProblemDetails y sin detalles internos
app.UseStatusCodePages();    // un 404 o un 405 sin cuerpo también sale en ProblemDetails

app.UseAuthentication();     // lee el token, si viene
app.UseAuthorization();      // decide: sin usuario identificado, 401

// El documento y su página, sólo en desarrollo (como la plantilla), y públicos a propósito: quien llama los lee antes
// de tener un token. El documento queda en /openapi/v1.json y la página en /scalar/v1.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference(opciones => opciones
            .WithTitle("Tramos — API")
            .AddPreferredSecuritySchemes([EsquemaBearer.Nombre]))
        .AllowAnonymous();
}

// Las capas que la WebAPI alcanza por sus referencias. No es una operación del caso: no entra en el documento y
// queda pública, como en los pasos anteriores.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
}).AllowAnonymous().ExcludeFromDescription();

app.MapControllers();        // sin esta línea, ningún controlador recibe pedidos

app.Run();
