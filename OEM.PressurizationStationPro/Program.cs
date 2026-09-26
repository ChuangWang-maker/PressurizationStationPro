using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using xbd.DataConvertLib;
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

            /*plc = new Plc(CpuType.S7200Smart,"192.168.1.150",0,0);
            plc.Open();

            while (true) {
                stopwatch = Stopwatch.StartNew();
                plc.ReadBytes(DataType.Memory, 0, 0, 32);
                Console.WriteLine(stopwatch.ElapsedMilliseconds);
            }*/

            /*var result = getInfoFromFile("xbd.ControlLib.dll");

            if (result.IsSuccess)
            {
                MessageBox.Show("读取文件成功：" + result.Content);
            }
            else
            {
                MessageBox.Show("读取文件失败：" + result.Message);
            }*/

            Application.Run(new FrmMain());
        }

        /*public static OperateResult<string> getInfoFromFile(string path)
        {
            if (File.Exists(path))
            {
                return OperateResult.CreateSuccessResult("测试数据");
            }
            else
            {
                return OperateResult.CreateFailResult<string>("文件不存在");
            }
        }*/

 /*       private static Plc plc;
        private static Stopwatch stopwatch;*/
    }
}
