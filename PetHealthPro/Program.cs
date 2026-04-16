namespace PetHealthPro
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Database.Inicializar();

            Application.Run(new Form1());
        }
    }
}