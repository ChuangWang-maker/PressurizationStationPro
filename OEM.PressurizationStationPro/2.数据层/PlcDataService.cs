using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using xbd.DataConvertLib;

namespace OEM.PressurizationStationPro
{
    /// <summary>
    /// 业务类：核心是方法
    /// </summary>
    public class PlcDataService
    {
        /// <summary>
        /// 第一次扫描的标志位
        /// </summary>
        public bool IsFirstScan { get; set; } = true;
        /// <summary>
        /// 当前通信状态
        /// </summary>
        public bool IsConnected {  get; set; } = false;
        /// <summary>
        /// 通信错误次数
        /// </summary>
        public int ErrorTimes { get; set; }
        /// <summary>
        /// 允许错误次数
        /// </summary>
        public int AllowErrorTimes { get; set; } = 3;

        //私有字段：PLC通信对象
        private S7NetLib s7Net = null;

        /// <summary>
        /// 公有方法：建立连接
        /// </summary>
        /// <param name="sysInfo"></param>
        /// <returns></returns>
        public OperateResult Connect(SysInfo sysInfo)
        {
            s7Net = new S7NetLib(sysInfo.CpuType,sysInfo.IPAddress,sysInfo.Rack,sysInfo.Slot);
            return s7Net.Connect();
        }

        /// <summary>
        /// 公有方法：断开连接
        /// </summary>
        public void DisConnect()
        {
            if (s7Net != null)
            {
                s7Net.DisConnect();
            }
        }
        
        /// <summary>
        /// 数据读取
        /// </summary>
        /// <returns></returns>
        public OperateResult<PlcData> ReadPLCData()
        {
            //批量读取
            int byteCount = 44;

            var result = this.s7Net.ReadByteArray(xbd.s7netplus.DataType.DataBlock,1,0,byteCount);

            if (result.IsSuccess && result.Content.Length == byteCount)
            {
                //数据解析
                PlcData plcData = new PlcData();

                //布尔解析 DB1.DBX0.0   先确定类，再确定方法
                plcData.InPump1State = BitLib.GetBitFromByteArray(result.Content, 0, 0);
                plcData.InPump2State = BitLib.GetBitFromByteArray(result.Content, 0, 1);
                plcData.CirclePump1State = BitLib.GetBitFromByteArray(result.Content, 0, 2);
                plcData.CirclePump2State = BitLib.GetBitFromByteArray(result.Content, 0, 3);
                plcData.ValveInState = BitLib.GetBitFromByteArray(result.Content, 0, 4);
                plcData.ValveOutState = BitLib.GetBitFromByteArray(result.Content, 0, 5);
                plcData.SysRunState = BitLib.GetBitFromByteArray(result.Content, 0, 6);
                plcData.SysAlarmState = BitLib.GetBitFromByteArray(result.Content, 0, 7);

                //浮点解析  DB1.DBD4
                plcData.PressureIn = FloatLib.GetFloatFromByteArray(result.Content, 4);
                plcData.PressureOut = FloatLib.GetFloatFromByteArray(result.Content, 8);
                plcData.TempIn1 = FloatLib.GetFloatFromByteArray(result.Content, 12);
                plcData.TempIn2 = FloatLib.GetFloatFromByteArray(result.Content, 16);
                plcData.TempOut = FloatLib.GetFloatFromByteArray(result.Content, 20);
                plcData.PressureTank1 = FloatLib.GetFloatFromByteArray(result.Content, 24);
                plcData.PressureTank2 = FloatLib.GetFloatFromByteArray(result.Content, 28);
                plcData.LevelTank1 = FloatLib.GetFloatFromByteArray(result.Content, 32);
                plcData.LevelTank2 = FloatLib.GetFloatFromByteArray(result.Content, 36);
                plcData.PressureTankOut = FloatLib.GetFloatFromByteArray(result.Content, 40);

                return OperateResult.CreateSuccessResult(plcData);
            }
            else
            {
                return OperateResult.CreateFailResult<PlcData>(result.Message);
            }
        }
    }
}
