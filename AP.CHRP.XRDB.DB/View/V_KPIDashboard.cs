using System;

namespace AP.CHRP.XRDB.DB.DataTable
{
    public partial class V_KPIDashboard
    {
        public V_KPIDashboard() { }

        private int _UserID;
        public virtual int UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }

        private int _TotalUsers;
        public virtual int TotalUsers
        {
            get { return _TotalUsers; }
            set { _TotalUsers = value; }
        }

        private int _TotalTrainers;
        public virtual int TotalTrainers
        {
            get { return _TotalTrainers; }
            set { _TotalTrainers = value; }
        }

        private int _TotalDepartments;
        public virtual int TotalDepartments
        {
            get { return _TotalDepartments; }
            set { _TotalDepartments = value; }
        }

        private int _TotalEvents;
        public virtual int TotalEvents
        {
            get { return _TotalEvents; }
            set { _TotalEvents = value; }
        }

        private int _TrainingCompleted;
        public virtual int TrainingCompleted
        {
            get { return _TrainingCompleted; }
            set { _TrainingCompleted = value; }
        }
    }
}