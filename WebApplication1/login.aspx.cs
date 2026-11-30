using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;

public partial class login : System.Web.UI.Page
{

    SqlCommand cmd;
    SqlConnection con;
    SqlDataAdapter adr;
    DataTable dt;
    String ls_sql = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        adr = new SqlDataAdapter();
        con = new SqlConnection(@"Data Source=DESKTOP-0GH921J;Initial Catalog=bill_sys; User Id=sa;password=abc123;");
        con.Open();
        cmd = new SqlCommand(" ", con);

        Text_username.Focus();
        
    }

    protected void Button_Click(object sender, EventArgs e)
    {
        string ls_username = "", ls_password = "";
        if (Text_username.Text.Trim() == "")
        {
            ShowMessage("", "User Name must be entered");
            Text_username.Focus();
            return;
        }
        if (Text_password.Text.Trim() == "")
        {
            ShowMessage("", "Password  must be entered");
            Text_password.Focus();
            return;
        }
        if (Text_username.Text.Trim() == "" && Text_password.Text.Trim() == "")
        {
            ShowMessage("", "User Name and Password must be entered");
            Text_password.Focus();
            return;
        }
        ls_sql = "";
        ls_sql += "    Select  Username,Password   ";
        ls_sql += "    From   login                ";
        ls_sql += "    Where  Username= '" + Text_username.Text + "'";

        cmd.CommandText = ls_sql;

        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);

        if (dt.Rows.Count > 0)
        {
            ls_username = dt.Rows[0]["Username"].ToString().Trim();
            ls_password = dt.Rows[0]["Password"].ToString().Trim();

        }
        if (ls_username != Text_username.Text.Trim())
        {

            ShowMessage(" ", "Invalid User Name");
            Text_username.Text = "";
            Text_username.Focus();
            return;
        }

        if (ls_password != Text_password.Text.Trim())
        {
            ShowMessage("", "Invalid Password");
            Text_password.Focus();
            return;
        }
        else
        {
            Response.Redirect("~/Master/home.aspx");
        }

        con.Close();

    }

    private void ShowMessage(string Message, string Title)
    {
        ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("alert('{1}', '{0}');", Message, Title), true);

    }
}

