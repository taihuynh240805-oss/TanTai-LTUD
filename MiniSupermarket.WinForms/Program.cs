namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Khởi chạy màn hình đăng nhập (FormLogin) đầu tiên theo yêu cầu Buổi 2
            Application.Run(new FormLogin());
        }
    }
}
