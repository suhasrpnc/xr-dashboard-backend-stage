using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using AP.CHRP.XRDB.AC.DataContract;
using AP.CHRP.XRDB.DB.DataTable;

namespace AP.CHRP.XRDB.DT.User
{
    [DataContract]
    public class get_UserAnalytics_OP : AC_BC_DataContract
    {

        [DataMember]
        public V_KPIDashboard m_analytics { get; set; }

        public get_UserAnalytics_OP()
        {
            m_analytics = new V_KPIDashboard();
        }
    }
}