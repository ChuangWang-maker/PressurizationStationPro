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
        //当前登录的用户
        public static SysAdmin CurrentUser;

        //锁屏时间的嘀嗒次数
        public static int TickCount {  get; set; }
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string connStr = "Data Source = " + Application.StartupPath +
                "\\DataBase\\PressurizationStationDB.db;Pooling = true;FailIfMissing = true";
            new SQLiteService().SetConnectStr(connStr);

            Application.Run(new FrmMain());
        }
    }
}
