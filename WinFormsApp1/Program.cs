namespace WinFormsApp1
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetColorMode(SystemColorMode.System);

            // Всегда начинаем с формы входа
            Form1 loginForm = new();
            Application.Run(loginForm);
        }
    }
}
