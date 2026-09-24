using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using xbd.s7netplus;

namespace OEM.PressurizationStationPro
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            plc = new Plc(CpuType.S7200Smart,"192.168.1.150",0,0);
            plc.Open();

            while (true) {
                stopwatch = Stopwatch.StartNew();
                plc.ReadBytes(DataType.Memory, 0, 0, 32);
                Console.WriteLine(stopwatch.ElapsedMilliseconds);
            }

            //Application.Run(new FrmMain());
        }

        private static Plc plc;

        private static Stopwatch stopwatch;
    }
}
