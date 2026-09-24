using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using xbd.DataConvertLib;
using xbd.s7netplus;

namespace OEM.PressurizationStationPro
{
    /// <summary>
    /// 通信类
    /// </summary>
    public class S7NetLib
    {
        #region 参数定义

        /// <summary>
        /// 私有字段
        /// </summary>
        private Plc siemens;

        /// <summary>
        /// 共有属性
        /// </summary>
        public CpuType CpuType { get; set; }
        public string IPAddress { get; set; }
        public short Rack { get; set; }//机架
        public short Slot { get; set; }//槽位（插槽）
        #endregion
        #region 构造方法

        /// <summary>
        /// 无参构造函数
        /// </summary>
        public S7NetLib()
        {

        }
        /// <summary>
        /// 有参构造函数
        /// </summary>
        /// <param name="cpuType"></param>
        /// <param name="ip"></param>
        /// <param name="rack"></param>
        /// <param name="slot"></param>
        public S7NetLib(CpuType cpuType, string ip, short rack, short slot)
        {
            this.CpuType = cpuType;
            this.IPAddress = ip;
            this.Rack = rack;
            this.Slot = slot;
        }
        #endregion
        #region 成员方法

        /// <summary>
        /// 联立PLC连接
        /// </summary>
        /// <returns></returns>
        public OperateResult Connect()
        {
            try
            {
                //如果已经连接，先断开再重新连
                if (this.siemens != null && this.siemens.IsConnected)
                {
                    this.siemens.Close();
                }
                //重新连接
                siemens = new Plc(CpuType, IPAddress, Rack, Slot);
                siemens.Open();
                return OperateResult.CreateSuccessResult();
            }
            catch (Exception ex)
            {
                return OperateResult.CreateFailResult(ex.Message);
            }
        }
        /// <summary>
        /// 断开PLC连接
        /// </summary>
        public void DisConnect()
        {
            if (this.siemens != null && this.siemens.IsConnected)
            {
                this.siemens.Close();
            }
        }
        #endregion
    }
}
