using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;

/// <summary>
/// Summary description for MessageBox
/// </summary>
public static class MessageBox
{

    public static string Successfull(string msg)
    {
        string data = "<div class='alert alert-success alert-white rounded'> <button type='button' data-dismiss='alert' aria-hidden='true' class='close'>×</button><div class='icon'> <i class='fa fa-check'></i></div> " + msg + "</div>";
        //string data = "<div class='alert alert-success alert-white rounded'><div class='icon'> <i class='fa fa-check'></i></div><button aria-hidden='true' data-dismiss='alert' class='close' type='button'>×</button>" + msg + "</div>";
        return data;
    }
    public static string Error(string msg)
    {
        string data = "<div class='alert alert-danger alert-white rounded'> <button type='button' data-dismiss='alert' aria-hidden='true' class='close'>×</button><div class='icon'> <i class='fa fa-times-circle'></i></div> " + msg + "</div>";
      //  string data = " <div class='alert alert-danger'><div class='icon'> <i class='fa fa-check'></i></div><button aria-hidden='true' data-dismiss='alert' class='close' type='button'>×</button>" + msg + "</div>";
        return data;
    }
    public static void SweetSuccess(string msg, Page pg)
    {
        ScriptManager.RegisterStartupScript(pg, pg.GetType(), "Popup", "successalert('"+msg+"');", true);
    }
    public static void Sweeterror(string msg,Page pg)
    {
        ScriptManager.RegisterStartupScript(pg, pg.GetType(), "Popup", "errorsalert('"+ msg + "');", true);

    }

    public static void Sweetverify(string text, Page pg,string confirmUrl,string cancelUrl)
    {
        ScriptManager.RegisterStartupScript(pg, pg.GetType(), "Popup", "verify('" + text + "','"+confirmUrl+"','"+cancelUrl+"');", true);

    }

    public static void Show(string v1, string v2)
    {
        throw new NotImplementedException();
    }
}