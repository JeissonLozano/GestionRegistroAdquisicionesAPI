using GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Commands;
using GestionRegistroAdquisiciones.Infraestructura.Extensiones;
using GestionRegistroAdquisiciones.Infraestructura.Persistencia;
using Microsoft.OpenApi.Models;
using System.Reflection;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AgregarInfraestructura();

builder.Services.AddCors(option =>
{
    option.AddPolicy("AllowSpecificOrigin", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
    });
});

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CrearAdquisicionCommand).Assembly));

builder.Services.AddControllers();

builder.Services.AddSwaggerGen(cfg =>
{
    cfg.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Backend - API de Gestión de Registro de Adquisiciones",
        Version = "v1.0.0",
        Description = "API REST completa para gestionar adquisiciones y su historial de modificaciones. " +
                     "Permite crear, consultar, modificar y desactivar adquisiciones, así como " +
                     "consultar el historial completo de cambios realizados.",
        Contact = new OpenApiContact
        {
            Name = "Jeisson Julian Lozano Ortiz",
            Email = "ing.jeissonlozano@hotmail.com",
            Url = new Uri("https://github.com/JeissonLozano")
        }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    
    if (File.Exists(xmlPath))
    {
        cfg.IncludeXmlComments(xmlPath);
    }

    cfg.CustomSchemaIds(type => type.Name);
    cfg.EnableAnnotations();
    cfg.MapType<DateTime>(() => new OpenApiSchema { Type = "string", Format = "date-time" });
    cfg.MapType<decimal>(() => new OpenApiSchema { Type = "number", Format = "decimal" });
    cfg.DocInclusionPredicate((docName, apiDesc) => true);
});

WebApplication app = builder.Build();

app.UseCors("AllowSpecificOrigin");

using IServiceScope scope = app.Services.CreateScope();
IServiceProvider servicios = scope.ServiceProvider;
ContextoBaseDatos contexto = servicios.GetRequiredService<ContextoBaseDatos>();
InicializadorBaseDatos.Seed(contexto);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    
    app.UseSwaggerUI(cfg =>
    {
        cfg.SwaggerEndpoint("/swagger/v1/swagger.json", "API de Adquisiciones v1.0.0");
        cfg.RoutePrefix = "swagger";
        cfg.DocumentTitle = "Documentación API de Gestión de Adquisiciones";
        cfg.DefaultModelsExpandDepth(-1);
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

