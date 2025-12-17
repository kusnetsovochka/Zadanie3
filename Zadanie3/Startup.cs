using Microsoft.OpenApi;

namespace Zadanie3;

public class Startup
{
    public IConfiguration Configuration { get; }
// создание конфигурации приложения
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }
    // ConfigureServices -  метод, в котором задается, какие сервисы будут создаваться
    public void ConfigureServices(IServiceCollection services)
    {
        // AddMvc - регистрирует сервисы, необходимые для работы
        services.AddMvc();
        // AddSwaggerGen -визуал
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
        });
    }
//Configure - настройка приложения
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        //UseRouting - маршрутизация
        //UseEndpoints - точки взаимодействия с сервером (адреа сайта)
        app.UseRouting();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
        // MapControllers - объединение ендпоинтов (калькулейшенс)
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
        });
    }
}