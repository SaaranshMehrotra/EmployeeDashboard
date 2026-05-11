<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="Calendar.aspx.cs" Inherits="EmployeeTaskMangement.Calendar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

  <!-- FullCalendar CSS -->
    <link href="https://cdn.jsdelivr.net/npm/fullcalendar@6.1.11/index.global.min.css"
        rel="stylesheet" />

    <!-- FullCalendar JS -->
    <script src="https://cdn.jsdelivr.net/npm/fullcalendar@6.1.11/index.global.min.js"></script>

    <!-- SweetAlert -->
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <style>

        #calendar {
            background: white;
            padding: 20px;
            border-radius: 15px;
            min-height: 700px;
        }

    </style>

    <div class="container-fluid">

        <div class="card shadow">

            <div class="card-body">

                <h3 class="mb-4">
                    Task Calendar
                </h3>

                <div id="calendar"></div>

            </div>

        </div>

    </div>

    <script>

        document.addEventListener('DOMContentLoaded', function () {

            var calendarEl = document.getElementById('calendar');

            fetch('Calendar.aspx/GetEvents', {

                method: 'POST',

                headers: {
                    'Content-Type': 'application/json; charset=utf-8'
                },

                body: '{}'

            })

            .then(response => response.json())

            .then(data => {

                console.log(data);

                var calendar = new FullCalendar.Calendar(calendarEl, {

                    initialView: 'dayGridMonth',

                    height: 700,

                    events: data.d,

                    eventClick: function (info) {

                        Swal.fire({

                            title: info.event.title,

                            html:
                                "<b>Status :</b> " +
                                info.event.extendedProps.status +

                                "<br><br>" +

                                "<b>Date :</b> " +
                                info.event.startStr,

                            icon: 'info'

                        });

                    }

                });

                calendar.render();

            })

            .catch(error => {

                console.log(error);

            });

        });

    </script>

</asp:Content>
