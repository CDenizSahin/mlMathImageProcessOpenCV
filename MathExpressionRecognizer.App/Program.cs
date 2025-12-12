namespace MathExpressionRecognizer.App;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        try
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
        catch (Exception ex)
        {
            ShowFatal(ex);
        }
    }

    private static void OnThreadException(object? sender, ThreadExceptionEventArgs e) => ShowFatal(e.Exception);

    private static void OnUnhandledException(object? sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
            ShowFatal(ex);
        else
            ShowFatal(new Exception("Bilinmeyen hata: " + e.ExceptionObject));
    }

    private static void ShowFatal(Exception ex)
    {
        MessageBox.Show($"Uygulama başlatılırken beklenmeyen hata oluştu:\n{ex}", "Kritik Hata",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}