namespace Amethyst.Windows
{
    class Program
    {

        [STAThread]
                static void Main()
        {

            ApplicationConfiguration.Initialize();
            MainWindow amethystWindow = new MainWindow();

            Console.WriteLine("Project Amethyst Initialized");
            const string appName = "Amethyst";
            const string appVersion = "0.1.0";
            const string developerName = "Flame Code Studio";
            bool debugOn = true;



            Console.WriteLine($"Application: {appName}");
            Console.WriteLine($"Version: {appVersion}");
            Console.WriteLine($"Developer: {developerName}");
            
            if (debugOn)
            {
                Console.WriteLine("[DEBUG] Debug mode enabled");
            }
            else
            {
                Console.WriteLine("[DEBUG] Debug mode disabled");
            }

            Application.Run(amethystWindow);
        }
    }
}