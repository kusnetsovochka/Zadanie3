using Zadanie3;
// создание приложения - сервера
public class Program
{
    // string[] args - аргументы, которые передаются при запуске программы
    public static void Main(string[] args)
    {
        CreateHostBuilder(args).Build().Run();
    }
// IHostBuilder - основа сайта
    private static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder => { webBuilder.UseStartup<Startup>(); }) // использовать стартап(файл с параметрами работы приложения)
            .ConfigureServices(services => // задаем сервисы для приложения
            {
                services.AddControllers(); // добавляем контроллер
            });
}