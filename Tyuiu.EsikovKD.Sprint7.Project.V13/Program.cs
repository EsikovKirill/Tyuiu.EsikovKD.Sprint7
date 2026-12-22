namespace Tyuiu.EsikovKD.Sprint7.Project.V13
{
    internal static class Program
    {
        // Точка входа в программу
        [STAThread]
        static void Main()
        {
            // Стандартная настройка WinForms (шрифт, DPI и т.д.)
            ApplicationConfiguration.Initialize();
            // Открываем главное окно приложения
            Application.Run(new FormMain_EKD());
        }
    }
}
