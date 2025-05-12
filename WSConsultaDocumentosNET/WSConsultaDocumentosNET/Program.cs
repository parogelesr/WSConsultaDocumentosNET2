using CD_CapaEntidad;
using CD_CapaNegocio;
using CD_CapaDatos;
using AWS;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Amazon.S3;
using Amazon.Extensions.NETCore.Setup;
using Amazon;

var builder = WebApplication.CreateBuilder(args);

// Configuración base
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
var configAWS = ConsultaDataConfig.InicializarVariables(); // Esto usa tu caché
builder.Services.AddSingleton(configAWS); // Registra como singleton
builder.Services.AddSingleton<IAmazonS3>(provider =>
{
    var config = provider.GetRequiredService<ConfiguracionSistema>();
    return new AmazonS3Client(
        config.userAWS,
        config.passAWS,
        RegionEndpoint.USEast1 // Cambia por tu región
    );
});

// Registro de servicios - VERSIÓN CORREGIDA
builder.Services.AddSingleton<IWcfDianService, WcfDianService>();
builder.Services.AddSingleton<FuncionesWSDIAN21>();

// Capa de Datos
builder.Services.AddSingleton<BdConexion>();

// AWS Services
builder.Services.AddScoped<IDownloadFilesAWS>(provider =>
    new DownloadFilesAWS(
        provider.GetRequiredService<ConfiguracionSistema>().userAWS,
        provider.GetRequiredService<ConfiguracionSistema>().passAWS
    )
);

// Registro de Procesa y sus dependencias
builder.Services.AddScoped<Procesa>();
builder.Services.AddScoped<RecuperacionXml>();
builder.Services.AddScoped<JwtProcesos>();  // Añadido
builder.Services.AddScoped<IAWSConceptos, AWSConceptos>(); // Añadido

// Configuración AWS S3 (requiere AWSSDK.S3 NuGet)
//builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
//builder.Services.AddAWSService<IAmazonS3>();

var app = builder.Build();

// Middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}"
    );
});

app.Run();