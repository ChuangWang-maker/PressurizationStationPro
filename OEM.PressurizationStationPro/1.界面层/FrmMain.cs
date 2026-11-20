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
using xbd.ControlLib;

namespace OEM.PressurizationStationPro
{
    public partial class FrmMain : Form
    {
        #region 窗体加载初始化（1.Set配置加载；2.）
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

        public FrmMain()
        {
            InitializeComponent();

            //创建ini初始化文件
            //infoService.SetSysInfoToPath(sysInfo,sysInfoPath);

            this.Load += FrmMain_Load;
            this.FormClosing += FrmMain_FormClosing;
        }
        private void FrmMain_Load(object sender, EventArgs e)
        {
            this.sysInfo = infoService.GetSysInfoFromPath(this.sysInfoPath);

            if (sysInfo == null)
            {
                new FrmMsgNoAck("系统配置加载失败！", "系统配置").ShowDialog();
                return;
            }

            cts = new CancellationTokenSource();

            Task.Run(new Action(() =>
            {
                PLCCommunication();
            }));
        }
        #endregion

        /// <summary>
        /// 多线程取消源
        /// </summary>
        private CancellationTokenSource cts;
        private PlcDataService dataService = new PlcDataService();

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

                    Thread.Sleep(300);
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

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            cts?.Cancel();
        }

        /// <summary>
        /// 通用更新UI界面
        /// </summary>
        /// <param name="plcData"></param>
        private void UpdateUIData(PlcData plcData)
        {
            if (this.InvokeRequired)
            {
                try
                {
                    //委托处理
                    this.Invoke(new Action<PlcData>(UpdateUIData), plcData);
                }
                catch (Exception)
                {
                    return;
                }
            }
            else
            {
                //左侧仪表
                this.lbl_PressureIn.Text = plcData.PressureIn.ToString("f2") + " bar";
                this.lbl_PressureOut.Text = plcData.PressureOut.ToString("f2") + " bar";
                this.meter_PressureIn.Value = plcData.PressureIn;
                this.meter_PressureOut.Value = plcData.PressureOut;

                //底部仪表
                this.ms_TempIn1.ParamValue = plcData.TempIn1;
                this.ms_TempIn2.ParamValue = plcData.TempIn2;
                this.ms_TempOut.ParamValue = plcData.TempOut;
                this.ms_PressureTank1.ParamValue = plcData.PressureTank1;
                this.ms_PressureTank2.ParamValue = plcData.PressureTank2;
                this.ms_PressureTankOut.ParamValue = plcData.PressureTankOut;

                //系统状态
                this.led_RunState.State = plcData.SysRunState;
                this.led_SysAlarmState.State = plcData.SysAlarmState;

                //系统参数
                this.lbl_PressureTank1.Text = plcData.PressureTank1.ToString("f2");
                this.lbl_LevelTank1.Text = plcData.LevelTank1.ToString("f2");
                this.lbl_PressureTank2.Text = plcData.PressureTank2.ToString("f2");
                this.lbl_LevelTank2.Text = plcData.LevelTank2.ToString("f2");
                this.lbl_PressureTankOut.Text = plcData.PressureTankOut.ToString("f2");

                //流程图温度、泵和阀门状态
                this.lbl_TempIn1.Text = plcData.TempIn1.ToString("f2");
                this.lbl_TempIn2.Text = plcData.TempIn2.ToString("f2");
                this.lbl_TempOut.Text = plcData.TempOut.ToString("f2");

                this.pump_In1.IsRun = plcData.InPump1State;
                this.pump_In2.IsRun = plcData.InPump2State;

                this.valve_In.State = plcData.ValveInState;
                this.valve_Out.State = plcData.ValveOutState;

                this.motor_Pump1.PumpState = plcData.CirclePump1State ? PumpState.运行 : PumpState.停止;
                this.motor_Pump2.PumpState = plcData.CirclePump2State ? PumpState.运行 : PumpState.停止;

                //按2米量程显示储罐液位百分比
                const float tankLevelRange = 2.0f;
                const float percentScale = 100.0f;
                this.wave_Tank1.Value = Convert.ToInt32((plcData.LevelTank1 / tankLevelRange) * percentScale);
                this.wave_Tank2.Value = Convert.ToInt32((plcData.LevelTank2 / tankLevelRange) * percentScale);

                this.lbl_PreTankOut.Text = plcData.PressureTankOut.ToString("f2");

                //根据循环泵状态显示操作按钮文字
                this.btn_Pump1.Text = plcData.CirclePump1State ? "停止" : "启动";
                this.btn_Pump2.Text = plcData.CirclePump2State ? "停止" : "启动";
            }
        }

        #region 事件绑定
        private void btn_Pump1_Click(object sender, EventArgs e)
        {
            dataService.CirclePump1Control(this.btn_Pump1.Text == "启动");
        }

        private void btn_Pump2_Click(object sender, EventArgs e)
        {
            dataService.CirclePump2Control(this.btn_Pump2.Text == "启动");
        }

        private void toggle_Pump1_CheckedChanged(object sender, EventArgs e)
        {
            if (dataService.InPump1Control(this.toggle_Pump1.Checked) == false)
            {
                this.toggle_Pump1.CheckedChanged -= toggle_Pump1_CheckedChanged;
                this.toggle_Pump1.Checked = !this.toggle_Pump1.Checked;
                this.toggle_Pump1.CheckedChanged += toggle_Pump1_CheckedChanged;
            }
        }

        private void toggle_Pump2_CheckedChanged(object sender, EventArgs e)
        {
            if (dataService.InPump2Control(this.toggle_Pump2.Checked) == false)
            {
                this.toggle_Pump2.CheckedChanged -= toggle_Pump2_CheckedChanged;
                this.toggle_Pump2.Checked = !this.toggle_Pump2.Checked;
                this.toggle_Pump2.CheckedChanged += toggle_Pump2_CheckedChanged;
            }
        }

        private void btn_SysReset_Click(object sender, EventArgs e)
        {
            dataService.SysReset();
        }

        private void btn_ParamSet_Click(object sender, EventArgs e)
        {
            new FrmParamSet(this.sysInfo, this.infoService, this.sysInfoPath).ShowDialog();
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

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
    }
}
