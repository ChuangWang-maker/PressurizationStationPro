using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using xbd.DataConvertLib;

namespace OEM.PressurizationStationPro
{
    public class HistoryDataService
    {
        /// <summary>
        /// 插入一条数据记录
        /// </summary>
        /// <param name="historyData"></param>
        /// <returns></returns>
        public bool AddHistoryData(HistoryData historyData)
        {
            string sql = "Insert into HistoryData (InsertTime,PressureIn,PressureOut,TempIn1,TempIn2,TempOut,PressureTank1," +
                "PressureTank2,LevelTank1,LevelTank2,PressureTankOut) " +
                "values (@InsertTime,@PressureIn,@PressureOut,@TempIn1,@TempIn2,@TempOut,@PressureTank1," +
                "@PressureTank2,@LevelTank1,@LevelTank2,@PressureTankOut)";

            SQLiteParameter[] parameters = new SQLiteParameter[]
            {
                new SQLiteParameter("@InsertTime",historyData.InsertTime.ToString("yyyy-MM-dd HH:mm:ss")),
                new SQLiteParameter("@PressureIn",historyData.PressureIn),
                new SQLiteParameter("@PressureOut",historyData.PressureOut),
                new SQLiteParameter("@TempIn1",historyData.TempIn1),
                new SQLiteParameter("@TempIn2",historyData.TempIn2),
                new SQLiteParameter("@TempOut",historyData.TempOut),
                new SQLiteParameter("@PressureTank1",historyData.PressureTank1),
                new SQLiteParameter("@PressureTank2",historyData.PressureTank2),
                new SQLiteParameter("@LevelTank1",historyData.LevelTank1),
                new SQLiteParameter("@LevelTank2",historyData.LevelTank2),
                new SQLiteParameter("@PressureTankOut",historyData.PressureTankOut),
            };

            return SQLiteHelper.ExecuteNonQuery(sql, parameters) == 1;
        }

        /// <summary>
        /// 按时间范围查询历史数据记录
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public OperateResult<List<HistoryData>> GetHistoryDataByTime(DateTime start, DateTime end)
        {
            string sql = "Select InsertTime,PressureIn,PressureOut,TempIn1,TempIn2,TempOut," +
                "PressureTank1,PressureTank2,LevelTank1,LevelTank2," +
                "PressureTankOut from HistoryData where InsertTime between @Start and @End";

            SQLiteParameter[] parameters = new SQLiteParameter[]
            {
                new SQLiteParameter("@Start", start),
                new SQLiteParameter("@End", end),
            };

            try
            {
                SQLiteDataReader dataReader = SQLiteHelper.ExecuteReader(sql, parameters);

                List<HistoryData> historyDatas = new List<HistoryData>();

                while (dataReader.Read())
                {
                    historyDatas.Add(new HistoryData()
                    {
                        InsertTime = Convert.ToDateTime(dataReader["InsertTime"]),
                        PressureIn = dataReader["PressureIn"].ToString(),
                        PressureOut = dataReader["PressureOut"].ToString(),
                        TempIn1 = dataReader["TempIn1"].ToString(),
                        TempIn2 = dataReader["TempIn2"].ToString(),
                        TempOut = dataReader["TempOut"].ToString(),
                        PressureTank1 = dataReader["PressureTank1"].ToString(),
                        PressureTank2 = dataReader["PressureTank2"].ToString(),
                        LevelTank1 = dataReader["LevelTank1"].ToString(),
                        LevelTank2 = dataReader["LevelTank2"].ToString(),
                        PressureTankOut = dataReader["PressureTankOut"].ToString(),
                    });
                }

                dataReader.Close();
                return OperateResult.CreateSuccessResult(historyDatas);
            }
            catch (Exception ex)
            {
                return OperateResult.CreateFailResult<List<HistoryData>>(ex.Message);
            }
        }
    }
}
