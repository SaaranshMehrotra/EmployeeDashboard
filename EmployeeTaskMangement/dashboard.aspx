<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="dashboard.aspx.cs" Inherits="EmployeeTaskMangement.dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    
      <%-- Dashboard.aspx --%>

    


<div class="container-fluid">

    <!-- 🔷 TASK CARDS -->
    <div class="row g-2">

        <!-- Admin -->
        <div id="divadmin" runat="server" visible="false" class="col-md-3">
            <div class="card shadow-sm border-0 h-100">
                <div class="card-body p-3">
                    <p class="text-muted mb-1">Total Tasks</p>
                    <h3 class="fw-bold mb-0">
                        <asp:Label ID="lblTotal" runat="server" Text="0" />
                    </h3>
                    <small class="text-muted">All Staff Tasks</small>
                </div>
            </div>
        </div>

        <!-- Staff -->
        <div id="divstaff" runat="server" visible="false" class="col-md-3">
            <div class="card shadow-sm border-0 h-100">
                <div class="card-body p-3">
                    <p class="text-muted mb-1">My Tasks</p>
                    <h3 class="fw-bold mb-0 text-primary">
                        <asp:Label ID="lblMyTasks" runat="server" Text="0" />
                    </h3>
                    <small class="text-muted">Your assigned tasks</small>
                </div>
            </div>
        </div>

        <!-- Pending -->
        <div id="divpending" runat="server" visible="false" class="col-md-3">
            <div class="card shadow-sm border-0 h-100">
                <div class="card-body p-3">
                    <p class="text-muted mb-1">Pending</p>
                    <h3 class="fw-bold text-warning mb-0">
                        <asp:Label ID="lblPending" runat="server" Text="0" />
                    </h3>
                    <small>Not completed</small>
                </div>
            </div>
        </div>

        <!-- Completed -->
        <div id="divcomplete" runat="server" visible="false" class="col-md-3">
            <div class="card shadow-sm border-0 h-100">
                <div class="card-body p-3">
                    <p class="text-muted mb-1">Completed</p>
                    <h3 class="fw-bold text-success mb-0">
                        <asp:Label ID="lblCompleted" runat="server" Text="0" />
                    </h3>
                    <small>Done tasks</small>
                </div>
            </div>
        </div>

        <!-- In Progress -->
        <div id="divprogress" runat="server" visible="false"  class="col-md-3">
            <div class="card shadow-sm border-0 h-100">
                <div class="card-body p-3">
                    <p class="text-muted mb-1">In Progress</p>
                    <h3 class="fw-bold text-info mb-0">
                        <asp:Label ID="lblInProgress" runat="server" Text="0" />
                    </h3>
                    <small>Working tasks</small>
                </div>
            </div>
        </div>

    </div>


    <!-- 🔷 DETAILED REPORTS (FIXED POSITION) -->
    <div  id="divDR" runat="server" visible="false" class="row mt-3">
        <div class="col-md-12">
            <div class="card shadow-sm border-0">
                <div class="card-body p-3">

                    <div class="d-flex justify-content-between align-items-center mb-3">
                        <h5 class="mb-0">Detailed Reports</h5>
                    </div>

                    <div class="row">

                        <!-- LEFT SIDE -->
                       <div class="col-md-4">

    <h2 class="text-primary mb-1">
        <%= lblTotal.Text %>
    </h2>

    <p class="text-muted mb-2">
        Total Tasks
    </p>

    <small class="text-muted">
        Task activity summary and engagement insights.
    </small>

</div>

                        <!-- RIGHT SIDE -->
                     
<div class="col-md-8">

    <!-- Pending -->
    <div class="mb-2">
        <small>
            Pending (<%= lblPending.Text %>)
        </small>

        <div class="progress" style="height:6px;">
            <div class="progress-bar bg-warning"
                style='width:<%= ViewState["pPending"] == null ? "0" : ViewState["pPending"].ToString() %>%'
            </div>
        </div>
    </div>

    <!-- Completed -->
    <div class="mb-2">
        <small>
            Completed (<%= lblCompleted.Text %>)
        </small>

        <div class="progress" style="height:6px;">
            <div class="progress-bar bg-success"
                 style='width:<%= ViewState["pCompleted"] ?? 0 %>%'>
            </div>
        </div>
    </div>

    <!-- In Progress -->
   <div class="mb-2">
    
    <small>
        In Progress (<%= lblInProgress.Text %>)
    </small>

   <div class="progress" style="height:6px;">

    <div class="progress-bar bg-info"
         role="progressbar"
         style='width:<%= ViewState["pInProgress"] %>%'>
    </div>

</div>

</div>

</div>

                    </div>

                </div>
            </div>
        </div>
    </div>


    <!-- 🔷 BUTTON -->
    <div id="divAllview" runat="server" visible="false" class="row mt-3">
        <div class="col-md-12 text-end">
            <a href="WorkTracker.aspx" class="btn btn-primary px-4">
                📋 View All Tasks
            </a>
        </div>
    </div>

</div>

</asp:Content>
