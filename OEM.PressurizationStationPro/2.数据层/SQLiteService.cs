using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OEM.PressurizationStationPro
{
    public class SQLiteService
    {
        //设置连接字符串
        public void SetConnectStr(string connStr)
        {
            SQLiteHelper.ConnString = connStr;
        }
    }
}
