using FitCR.Blazor.Components;
using FitCR.Controlador;
using FitCR.Controlador.Abstracciones;
using FitCR.Modelo;

namespace FitCR.Blazor
{
    internal static class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            // Servicios propios: un lector de datos por cada tipo de dato.
            builder.Services.AddScoped<IDataHandler<Usuario>, FileHandler<Usuario>>();
            builder.Services.AddScoped<IDataHandler<Entrenador>, FileHandler<Entrenador>>();
            builder.Services.AddScoped<IDataHandler<Rutina>, FileHandler<Rutina>>();
            builder.Services.AddScoped<IDataHandler<Visita>, FileHandler<Visita>>();
            builder.Services.AddScoped<IDataHandler<Medicion>, FileHandler<Medicion>>();
            builder.Services.AddScoped<IDataHandler<Clase>, FileHandler<Clase>>();
            builder.Services.AddScoped<IDataHandler<Meta>, FileHandler<Meta>>();
            builder.Services.AddScoped<IDataHandler<AumentoPeso>, FileHandler<AumentoPeso>>();

            // Servicios propios: el servicio de informacion y los controladores.
            builder.Services.AddScoped(typeof(InformationService));
            builder.Services.AddScoped(typeof(LoginController));
            builder.Services.AddScoped(typeof(RegistroController));
            builder.Services.AddScoped(typeof(HistorialController));
            builder.Services.AddScoped(typeof(AumentosController));
            builder.Services.AddScoped(typeof(EstadisticasController));
            builder.Services.AddScoped(typeof(ObjetivosController));
            builder.Services.AddScoped(typeof(InsigniasController));
            builder.Services.AddScoped(typeof(NotificacionesController));
            builder.Services.AddScoped(typeof(ClasesController));
            builder.Services.AddScoped(typeof(RutinasController));
            builder.Services.AddScoped(typeof(MedicionesController));
            builder.Services.AddScoped(typeof(VisitasController));
            builder.Services.AddScoped(typeof(PagosController));
            builder.Services.AddScoped(typeof(AdministradorController));
            builder.Services.AddScoped<IDataHandler<Administrador>, FileHandler<Administrador>>();
            builder.Services.AddScoped<IDataHandler<Pago>, FileHandler<Pago>>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}