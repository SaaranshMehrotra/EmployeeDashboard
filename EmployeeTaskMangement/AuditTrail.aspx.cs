using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json.Linq;

namespace EmployeeTaskMangement
{
    public partial class AuditTrail : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=Employeetask;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAudit();
            }
        }
        void LoadAudit()
        {
            
          SqlDataAdapter da = new SqlDataAdapter("SELECT TaskId, Client, ActionType, ChangedByName, ChangeDate, Description FROM AuditTrail ORDER BY ChangeDate DESC", con);
          DataTable dt = new DataTable();

            da.Fill(dt);
             rptAudit.DataSource = dt;
             rptAudit.DataBind();
            
        }
        protected string GetActionClass(object action)
        {
            string act = action.ToString().ToLower();

            if (act == "insert")
                return "badge badge-insert";
            else if (act == "update")
                return "badge badge-update";
            else if (act == "delete")
                return "badge badge-delete";

            return "badge";
        }
       
    }
}