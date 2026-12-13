using System;
using System.Windows.Forms;
using AOBS.Forms;
using AOBS.Services;

namespace AOBS
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                new GirisServisi().IlkYoneticiyiOlustur();
            }
            catch
            {

            }

            Application.Run(new GirisForm());
        }
    }
}
