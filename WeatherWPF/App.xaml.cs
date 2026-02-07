using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using Microsoft.Extensions.Configuration;
namespace WeatherWPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        public static IConfiguration Configuration { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            string exePath = AppDomain.CurrentDomain.BaseDirectory;

            // 2. Поднимаемся на 3 уровня вверх, чтобы попасть в корень проекта
            // (bin/Debug/net7.0 => ../../..)
            string projectRoot = Path.GetFullPath(Path.Combine(exePath, @"..\..\.."));

            // 3. Определяем полный путь к секретному файлу и примерному файлу
            string secretFile = Path.Combine(projectRoot, "appsettings.Secret.json");
            string exampleFile = Path.Combine(projectRoot, "appsettings.Example.json");

            // 4. Выбираем файл: сначала секретный, если его нет — примерный
            string configFile = File.Exists(secretFile) ? secretFile : exampleFile;

            // 5. Загружаем конфигурацию
            Configuration = new ConfigurationBuilder()
                .SetBasePath(projectRoot)
                .AddJsonFile(Path.GetFileName(configFile), optional: false, reloadOnChange: true)
                .Build();

            base.OnStartup(e);
        }


    }

}
