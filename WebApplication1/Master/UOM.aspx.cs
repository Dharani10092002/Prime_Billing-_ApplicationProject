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



public partial class UOM : System.Web.UI.Page
{

    SqlCommand cmd;
    SqlConnection con;
    string ls_sql;
    SqlDataAdapter adr;
    DataTable dt;

    protected void Page_Load(object sender, EventArgs e)
    {
        adr = new SqlDataAdapter();
        con = new SqlConnection("Data Source=DESKTOP-0GH921J;Initial Catalog=bill_sys; User Id=sa;password=abc123;");
        con.Open();
        cmd = new SqlCommand("", con);

        if (!IsPostBack)
        {
            f_viewgrid();
            btn_update.Enabled = false;
            txt_uomcode.Focus();
            btn_update.Visible = false;
            btn_insert.Visible = true;
            btn_delete.Visible = false;
        }
    }
    protected void btn_insert_Click(object sender, EventArgs e)
    {
        long ll_cnt = 0;

        if (!f_validate())
            return;

        ls_sql = " ";
        ls_sql += " Select count(*) as cnt                    ";
        ls_sql += " From uomdetails                           ";
        ls_sql += " Where uomcode  = '" + txt_uomcode.Text.Trim() + "' OR uomdesc= '" + txt_uomdesc.Text.Trim() + "' ";

        cmd.CommandText = ls_sql;
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch
        {
            ShowMessage("", "Failed");
            btn_clear_Click(sender, e);

            return;
        }

        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);

        if (dt.Rows.Count > 0)
        {
            ll_cnt = Convert.ToInt32(dt.Rows[0]["cnt"].ToString().Trim());
        }

        if (ll_cnt > 0)
        {
            ShowMessage(" ", "Records Already Exists");
            return;
        }

        ls_sql = " Insert into uomdetails ";
        ls_sql += " ( ";
        ls_sql += " uomcode, uomdesc";
        ls_sql += " )";
        ls_sql += " values ";
        ls_sql += "(";
        ls_sql += "  '" + txt_uomcode.Text.ToString().Trim() + "'";
        ls_sql += " ,'" + txt_uomdesc.Text.ToString().Trim() + "'";
        ls_sql += " )";

        cmd = new SqlCommand(ls_sql, con);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch
        {
            ShowMessage(" ", "Failed");
            return;
        }
        btn_clear_Click(sender, e);
        ShowMessage("", "Successfully Entered");
       
        f_viewgrid();

        txt_uomcode.Focus();
        con.Close();

    }

    protected void btn_clear_Click(object sender, EventArgs e)
    {
        txt_uomcode.Text = string.Empty;
        txt_uomdesc.Text = string.Empty;

        btn_update.Enabled = false;
        btn_clear.Enabled = true;
        txt_uomcode.Enabled = true;
        btn_update.Visible = false;
        btn_insert.Visible = true;
        btn_delete.Visible = false;
        txt_uomcode.Focus();
    }

    protected void btn_update_Click(object sender, EventArgs e)
    {
        if (!f_validate())
            return;

        ls_sql = "  Update uomdetails                                         ";
        ls_sql += "         Set   uomdesc = '" + txt_uomdesc.Text.Trim() + "' ";
        ls_sql += "         Where uomcode = '" + txt_uomcode.Text.Trim() + "' ";

        cmd = new SqlCommand(ls_sql, con);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch
        {
            ShowMessage(" ", "Update Failed");
            return;
        }

        btn_clear_Click(sender, e);
        ShowMessage(" ", "Updated Successfully");
        f_viewgrid();
        btn_insert.Enabled = true;
        btn_clear.Enabled = true;
        txt_uomcode.Enabled = true;
        btn_update.Visible = false;
        btn_insert.Visible = true;
        btn_delete.Visible = false;
        con.Close();
    }

    protected void btn_delete_Click(object sender, EventArgs e)
    {
        if (txt_uomcode.Text.Trim() == "")
        {
            ShowMessage(" ", "scode Must Be Needed");
            txt_uomdesc.Focus();
            return;
        }
        ls_sql = " Delete from uomdetails where uomcode='" + txt_uomcode.Text.Trim() + "'";
        cmd = new SqlCommand(ls_sql, con);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch
        {
            ShowMessage(" ", "c");
            return;
        }
        btn_clear_Click(sender, e);

        ShowMessage(" ", "Deleted Successfully");

        f_viewgrid();
        btn_insert.Enabled = true;
        btn_update.Visible = false;
        btn_insert.Visible = true;
        btn_delete.Visible = false;
        con.Close();

    }

    private void ShowMessage(string Message, string Title)
    {
        ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("alert('{1}', '{0}');", Message, Title), true);
    }

    protected Boolean f_validate()
    {
        if (txt_uomcode.Text.Trim() == "")
        {
            ShowMessage(" ", "uomcode Needed");
            txt_uomcode.Focus();
            return false;
        }

        if (txt_uomdesc.Text.Trim() == "")
        {
            ShowMessage(" ", "UOM Description Needed");
            txt_uomdesc.Focus();
            return false;
        }

        return true;
    }

    protected void f_viewgrid()
    {
        ls_sql = "";
        ls_sql += " Select uomcode, uomdesc   ";
        ls_sql += " From   uomdetails         ";
        ls_sql += " Order  By uomcode         ";

        cmd.CommandText = ls_sql;

        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);

        gv_uom.SelectedIndex = -1;

        gv_uom.DataSource = dt;
        gv_uom.DataBind();
    }

    protected void gv_uom_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string ls_uomcode = "";
        int rowindex = 0;

        if (e.CommandName == "btn_view")
        {
            rowindex = Convert.ToInt32(e.CommandArgument);
            gv_uom.SelectedIndex = rowindex;

            ls_uomcode = gv_uom.DataKeys[rowindex][0].ToString().Trim();

            ls_sql = "";
            ls_sql += " Select uomdesc                          ";
            ls_sql += " From   uomdetails                       ";
            ls_sql += " Where  uomcode  = '" + ls_uomcode + "'";

            cmd.CommandText = ls_sql;
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch
            {
                ShowMessage(" ", "Failed");
                return;
            }

            adr.SelectCommand = cmd;
            dt = new DataTable();
            adr.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                txt_uomdesc.Text = dt.Rows[0]["uomdesc"].ToString().Trim();
                txt_uomcode.Text = ls_uomcode;
            }

            btn_update.Enabled = true;
            txt_uomcode.Enabled = true;
            btn_update.Visible = true;
            btn_insert.Visible = false;
            btn_delete.Visible = true;

            con.Close();
        }
    }
    protected void gv_state_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

}

    
