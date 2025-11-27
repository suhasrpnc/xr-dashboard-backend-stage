using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AP.CHRP.XRDB.AC.BusinessLogic;
using AP.CHRP.XRDB.AC.DataBase;
using AP.CHRP.XRDB.DB.DataTable;
using AP.CHRP.XRDB.DT.User;

namespace AP.CHRP.XRDB.BL.User
{
    class get_UserAnalytics_BL : AC_BC_BusinessLogic
    {

        public get_UserAnalytics_BL(ref AC_MSSQL_Access dbc)
        {
            m_dbc = dbc;
        }

        public int get_UserAnalytics(ref get_UserAnalytics_IP ip, ref get_UserAnalytics_OP op)
        {
            m_WhereCondition = "WHERE UserID = " + ip.m_UserID;

            V_KPIDashboard m_analytics = new V_KPIDashboard();

            m_rc = m_dbc.SelectAnly(ref m_ErrorMessage, m_WhereCondition, ref m_analytics);
            if (m_rc < 0)
            {
                op.MessageInfo.ReturnMessage = m_ErrorMessage;
                op.MessageInfo.ReturnValue = -1;
                return -1;
            }

            op.m_analytics = m_analytics;

            return 0;
        }
    }
}