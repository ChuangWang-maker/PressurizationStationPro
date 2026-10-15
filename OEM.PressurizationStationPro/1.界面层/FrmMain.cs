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
        /// <summary>
        /// 系统配置对象
        /// </summary>
        private SysInfo sysInfo = new SysInfo();
        /// <summary>
        /// 系统配置文件服务对象
        /// </summary>
        private SysInfoService infoService = new SysInfoService();
        /// <summary>
        /// 系统配置文件路径
        /// </summary>
        private string sysInfoPath = Application.StartupPath + "\\SysInfo.ini";
        /// <summary>
        /// 多线程取消来源
        /// </summary>
        private CancellationTokenSource cts;
        private PlcDataService dataService = new PlcDataService();

        public FrmMain()
        {
            InitializeComponent();

            this.Load += FrmMain_Load;
            this.FormClosing += FrmMain_FormClosing;
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            cts?.Cancel();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            this.sysInfo = infoService.GetSysInfoFromPath(this.sysInfoPath);

            if (sysInfo == null)
            {
                new FrmMsgNoAck("系统配置加载失败！","系统配置").ShowDialog();
                return;
            }

            cts = new CancellationTokenSource();

            Task.Run(new Action(() =>
            {
                PLCCommunication();
            }));
        }

        #region 无边框拖动 

        private Point mPoint;
        private void Panel_MouseDown(object sender, MouseEventArgs e)
        {
            mPoint = new Point(e.X, e.Y);
        }

        private void Panel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(this.Location.X + e.X - mPoint.X, this.Location.Y + e.Y - mPoint.Y);
            }
        }
        #endregion

        private void btn_ParamSet_Click(object sender, EventArgs e)
        {
            new FrmParamSet(this.sysInfo,this.infoService,this.sysInfoPath).ShowDialog();
        }

        /// <summary>
        /// 多线程方法体，与PLC实时通信
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        private void PLCCommunication()
        {
            while (!cts.IsCancellationRequested)
            {
                //已经连接成功
                if (dataService.IsConnected)
                {
                    var data = dataService.ReadPLCData();
                    if (data.IsSuccess)
                    {
                        //清零错误次数
                        dataService.ErrorTimes = 0;

                        //更新
                        UpdateUIData(data.Content);

                        //逻辑

                        //存储
                    }
                    else
                    {
                        //容错次数
                        dataService.ErrorTimes++;

                        if (dataService.ErrorTimes >= dataService.AllowErrorTimes)
                        {
                            dataService.IsConnected = false;
                        }
                    }
                }
                //连接
                else
                {
                    //如果是第一次扫描，直接连接
                    //如果不是第一次扫描，先断开再连接
                    if (!dataService.IsConnected)
                    {
                        //重连周期
                        Thread.Sleep(3000);
                        //断开
                        dataService.DisConnect();
                    }
                    else
                    {
                        //容错次数
                        dataService.IsFirstScan = false;
                    }

                    //连接
                    var result = dataService.Connect(this.sysInfo);

                    dataService.IsConnected = result.IsSuccess;
                }
            }
        }

        /// <summary>
        /// 通用更新UI界面
        /// </summary>
        /// <param name="plcData"></param>
        private void UpdateUIData(PlcData plcData)
        {

        }
    }
}
