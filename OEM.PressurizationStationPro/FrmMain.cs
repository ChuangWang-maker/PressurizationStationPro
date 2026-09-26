using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using xbd.s7netplus;

namespace OEM.PressurizationStationPro
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();

            //第一种
            //siemens = new S7NetLib();
            //siemens.CpuType = CpuType.S7200Smart;
            //siemens.IPAddress = "192.168.1.150";
            //siemens.Rack = 0;
            //siemens.Slot = 0;

            //第二种
            siemens = new S7NetLib(CpuType.S7200Smart, "192.168.1.150", 0, 0);

            var result = siemens.Connect();

            if (result.IsSuccess)
            {
                //【1】单个变量读取
                /*var data = siemens.ReadVariable("DB1.DBD4");
                if (data.IsSuccess)
                {
                    MessageBox.Show(Convert.ToUInt32(data.Content).ConvertToFloat().ToString());
                }*/
                //【2】批量读取字节数组
                /*var data = siemens.ReadByteArray(DataType.DataBlock,1,0,20);

                if (data.IsSuccess)
                {
                    MessageBox.Show(BitConverter.ToString(data.Content));
                }*/

                //变量写入
                siemens.WriteVariable("DB1.DBX100.0",true);
                Thread.Sleep(100);
                siemens.WriteVariable("DB1.DBX100.0", false);


                //【3】读取类对象
                var data = siemens.ReadClass<PlcData>(1, 0);

                if (data.IsSuccess)
                {
                    label37.Text = data.Content.TempIn1.ToString("f2");
                    xbdPump1.IsRun = data.Content.InPump1State;
                }
            }
        }

        private S7NetLib siemens = null;
    }
}
