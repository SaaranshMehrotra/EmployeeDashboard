using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Sockets;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeTaskMangement
{
    public partial class Worktracker : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bindrepeater();
            }
        }

        private void bindrepeater()
        {
            BusinessLogic.BindRepeater(rptTasks, @"
          SELECT 
          T.Id,
          T.Client,
          U.name AS AssignedTo,
          T.WorkType,
          T.Status,
          T.WorkAllotted,
          T.EstimatedTimeMinutes,
          T.EstimatedReviewTimeMinutes,
          T.Priority,
          T.Deadline,
          T.WorkDescription,
          T.Remark
          FROM Tasks T
          LEFT JOIN Users U ON T.UserId = U.UserId
           ORDER BY T.Id DESC");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            LinkButton btnDelete = (LinkButton)sender;
            RepeaterItem item = (RepeaterItem)btnDelete.NamingContainer;

            Label lblId = (Label)item.FindControl("lblId");

            if (lblId != null && int.TryParse(lblId.Text, out int id))
            {
                BusinessLogic.execquery("DELETE FROM Tasks WHERE Id = " + id);

                Response.Write("<script>alert('Deleted Successfully');</script>");

                bindrepeater(); // Repeater refresh

                ClientScript.RegisterStartupScript(this.GetType(), "deleteAlert",
                "Swal.fire('Deleted!', 'Task deleted successfully.', 'success');",
                true);
            }
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(((LinkButton)sender).CommandArgument);

            Response.Redirect("WorkAllotted.aspx?Id=" + id);
        }
    }
}