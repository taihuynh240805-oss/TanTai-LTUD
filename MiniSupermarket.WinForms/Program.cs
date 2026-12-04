namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        /// <summary>
        /// Điểm khởi đầu chính của ứng dụng MiniSupermarket.WinForms.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain());
        }
    }
}
