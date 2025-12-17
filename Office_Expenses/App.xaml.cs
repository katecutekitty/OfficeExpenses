using System.Windows;
using System.Windows.Threading;
using System;

namespace Office_Expenses
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Глобальный обработчик ошибок (для отладки крашей)
            DispatcherUnhandledException += (sender, args) =>
            {
                MessageBox.Show($"Ошибка: {args.Exception.Message}\nStackTrace: {args.Exception.StackTrace}");
                args.Handled = true;
            };

            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
            {
                MessageBox.Show($"Необработанная ошибка: {(args.ExceptionObject as Exception)?.Message}");
            };
        }
    }

}