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
public partial class customer : System.Web.UI.Page
{
    SqlCommand cmd;
    SqlConnection con;
    string ls_sql;
    SqlDataAdapter adr;
    DataTable dt;

    protected void Page_Load(object sender, EventArgs e)
    {
        adr = new SqlDataAdapter();
        con = new SqlConnection(@"Data Source=DESKTOP-0GH921J;Initial Catalog=bill_sys;Persist Security Info=True;User ID=sa;Password=abc123");
        con.Open();
        cmd = new SqlCommand(" ", con);

        if (!IsPostBack)
        {
            ls_sql = " ";
            ls_sql += " Select statecode, statedesc   ";
            ls_sql += " From   statedetails                  ";
            ls_sql += " Order by statecode            ";

            f_filldropdownlist(ls_sql, ref ddl_state);
            txt_custname.Focus();
            f_viewgrid();
            NewId();

        }

        btn_update.Visible = false;
        btn_delete.Visible = false;

    }
    private void NewId()
    {
        SqlConnection con = new SqlConnection(@"Data Source =DESKTOP-0GH921J; Initial Catalog = bill_sys; User Id = sa; password = abc123; ");
        con.Open();
        string query = " Select isnull (max(cast(custcode as int)), 0) + 1 as Id FROM customer";
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            object result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                int Id = Convert.ToInt32(result);
                txt_custcode.Text = Id.ToString();
            }
            else
            {
                txt_custcode.Text = "1";
            }
        }
        txt_custcode.Enabled = false;
        con.Close();
    }


    protected void btn_insert_Click(object sender, EventArgs e)
    {
        long ll_cnt = 0;
        if (!f_validate())
            return;
        ls_sql = " ";
        ls_sql += " Select count(*) as cnt                                ";
        ls_sql += " From   customer                                       ";
        ls_sql += " Where  custcode = '" + txt_custcode.Text.Trim() + "' ";
        ;

        cmd.CommandText = ls_sql;

        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);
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
        if (dt.Rows.Count > 0)
        {
            ll_cnt = Convert.ToInt32(dt.Rows[0]["cnt"].ToString().Trim());
        }

        if (ll_cnt > 0)
        {
            ShowMessage(" ", "Code Already Exists");
            return;
        }

        ls_sql = " ";
        ls_sql += " Select count(*) as cnt                                ";
        ls_sql += " From   customer                                       ";
        ls_sql += " Where  phno  = '" + txt_phno.Text.Trim() + "'";

        cmd.CommandText = ls_sql;

        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);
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
        if (dt.Rows.Count > 0)
        {
            ll_cnt = Convert.ToInt32(dt.Rows[0]["cnt"].ToString().Trim());
        }

        if (ll_cnt > 0)
        {
            ShowMessage(" ", "Mobile no Already Exists");
            return;
        }
        ls_sql = " ";
        ls_sql += " Select count(*) as cnt                                ";
        ls_sql += " From   customer                                       ";
        ls_sql += " Where  email = '" + txt_email.Text.Trim() + "' ";
        ;

        cmd.CommandText = ls_sql;

        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);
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
        if (dt.Rows.Count > 0)
        {
            ll_cnt = Convert.ToInt32(dt.Rows[0]["cnt"].ToString().Trim());
        }

        if (ll_cnt > 0)
        {
            ShowMessage(" ", "EmailId Already Exists");
            return;
        }
        ls_sql = " ";
        ls_sql = " Insert into customer (custcode, custname, adr1, adr2, city, pin, statecode, phno, email) ";
        ls_sql += " values(                                                                                       ";
        ls_sql += "'" + txt_custcode.Text.Trim() + "'";
        ls_sql += " ,'" + txt_custname.Text.Trim() + "'";
        ls_sql += " ,'" + txt_adr1.Text.Trim() + "'";
        ls_sql += " ,'" + txt_adr2.Text.Trim() + "'";
        ls_sql += " ,'" + txt_city.Text.Trim() + "'";
        ls_sql += " ," + txt_pin.Text.Trim() + " ";
        ls_sql += " ,'" + ddl_state.SelectedValue.Trim() + "'";
        ls_sql += " ,'" + txt_phno.Text.Trim() + "'";
        ls_sql += " ,'" + txt_email.Text.Trim() + "'";
        ls_sql += " ) ";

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
        ShowMessage(" ", "Successfully Entered");
        btn_clear_Click(sender, e);
        txt_custcode.Enabled = false;
        f_viewgrid();
        //NewId();
        con.Close();
    }
    protected void btn_delete_Click(object sender, EventArgs e)
    {
        ls_sql = " ";
        ls_sql = " Delete from customer                       ";
        ls_sql += " Where custcode   = '" + txt_custcode.Text.Trim() + "'";

        cmd = new SqlCommand(ls_sql, con);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch
        {
            ShowMessage("", "Failed");
            return;
        }
        ShowMessage(" ", "Successfully Deleted");
        btn_clear_Click(sender, e);
        txt_custcode.Enabled = false;
        f_viewgrid();
        NewId();
        con.Close();
    }
    protected void btn_update_Click(object sender, EventArgs e)
    {

        if (!f_validate())
            return;

        ls_sql = " ";
        ls_sql = " Update customer                                           ";
        ls_sql += "    Set custname  ='" + txt_custname.Text + "'";
        ls_sql += "     ,  adr1      ='" + txt_adr1.Text + "'";
        ls_sql += "     ,  adr2      ='" + txt_adr2.Text + "'";
        ls_sql += "     ,  city      ='" + txt_city.Text + "'";
        ls_sql += "     ,  pin       ='" + txt_pin.Text.Trim() + "'";
        ls_sql += "     ,  statecode ='" + ddl_state.SelectedValue.Trim() + "'";
        ls_sql += "     ,  phno      ='" + txt_phno.Text + "'";
        ls_sql += "     ,  email     ='" + txt_email.Text + "'";
        ls_sql += "        Where custcode   = '" + txt_custcode.Text.Trim() + "'";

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
        ShowMessage(" ", "Successfully Updated");
        txt_custcode.Enabled = false;
        btn_clear_Click(sender, e);
        f_viewgrid();
        NewId();
        con.Close();

    }

    protected void btn_clear_Click(object sender, EventArgs e)
    {
        txt_custcode.Text = string.Empty;
        txt_custname.Text = string.Empty;
        txt_adr1.Text = string.Empty;
        txt_adr2.Text = string.Empty;
        txt_city.Text = string.Empty;
        txt_pin.Text = string.Empty;
        txt_phno.Text = string.Empty;
        txt_email.Text = string.Empty;
        txt_custcode.Enabled = false;
        ddl_state.SelectedValue = "-1";
        btn_insert.Visible = true;
        NewId();

    }
    private void ShowMessage(string Message, string Title)
    {
        ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("alert('{1}', '{0}');", Message, Title), true);
    }


    protected void f_filldropdownlist(string as_sql, ref DropDownList ddl)
    {
        cmd.CommandText = as_sql;

        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);

        ddl_state.Items.Clear();

        ddl_state.Items.Add("--Select--");
        ddl_state.Items[0].Value = "-1";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            ddl_state.Items.Add(dt.Rows[i][0].ToString().Trim());
            ddl_state.Items[i + 1].Value = dt.Rows[i][0].ToString().Trim();
            ddl_state.Items[i + 1].Text = dt.Rows[i][1].ToString().Trim();
        }
    }
    protected void f_viewgrid()
    {
        ls_sql = "";
        ls_sql += " Select c.custcode, c.custname, c.city, c.statecode, s.statedesc, c.phno   ";
        ls_sql += " From   customer c, statedetails s                                                ";
        ls_sql += " Where  c.statecode = s.statecode                                          ";
        ls_sql += " Order  By c.custcode                                                      ";

        cmd.CommandText = ls_sql;

        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch
        {
            ShowMessage("", "Failed");
            return;
        }

        gv_customer.SelectedIndex = -1;

        gv_customer.DataSource = dt;
        gv_customer.DataBind();
    }

    protected void gv_customer_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string ls_custcode = "";
        int rowindex = 0;

        if (e.CommandName == "btn_view")
        {
            rowindex = Convert.ToInt32(e.CommandArgument);
            gv_customer.SelectedIndex = rowindex;
            ls_custcode = gv_customer.DataKeys[rowindex][0].ToString().Trim();
            ls_sql = "";
            ls_sql += " Select custcode, custname, adr1, adr2, city, pin, statecode, phno, email  ";
            ls_sql += " From customer                                                                   ";
            ls_sql += " Where custcode = '" + ls_custcode + "'";

            cmd.CommandText = ls_sql;
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch
            {
                ShowMessage("", "Failed");
                return;
            }
            adr.SelectCommand = cmd;
            dt = new DataTable();
            adr.Fill(dt);


            if (dt.Rows.Count == 0)
            {
                ShowMessage("", "No Records");
                return;
            }

            if (dt.Rows.Count > 0)
            {
                txt_custcode.Text = dt.Rows[0]["custcode"].ToString().Trim();
                txt_custname.Text = dt.Rows[0]["custname"].ToString().Trim();
                txt_adr1.Text = dt.Rows[0]["adr1"].ToString().Trim();
                txt_adr2.Text = dt.Rows[0]["adr2"].ToString().Trim();
                txt_city.Text = dt.Rows[0]["city"].ToString().Trim();
                txt_pin.Text = dt.Rows[0]["pin"].ToString().Trim();
                ddl_state.SelectedValue = dt.Rows[0]["statecode"].ToString().Trim();
                txt_phno.Text = dt.Rows[0]["phno"].ToString().Trim();
                txt_email.Text = dt.Rows[0]["email"].ToString().Trim();
            }
            btn_update.Enabled = true;
            txt_custcode.Enabled = false;
            btn_update.Visible = true;
            btn_delete.Visible = true;
            btn_insert.Visible = false;
            con.Close();
        }
    }
    protected Boolean f_validate()
    {
        if (txt_custcode.Text.Trim() == "")
        {
            ShowMessage(" ", "Customer Code Needed");
            txt_custcode.Focus();
            return false;
        }
        if (txt_custname.Text.Trim() == "")
        {
            ShowMessage(" ", "Customer Name Needed");
            txt_custname.Focus();
            return false;


        }
        if (txt_adr1.Text.Trim() == "")
        {
            ShowMessage("", "Address Needed");
            txt_adr1.Focus();
            return false;
        }


        if (txt_city.Text.Trim() == "")
        {
            ShowMessage(" ", "City Detail Needed");
            txt_city.Focus();
            return false;
        }

        if (txt_phno.Text.Trim() == "")
        {
            ShowMessage(" ", "Phone Number Needed");
            txt_phno.Focus();
            return false;
        }

        return true;
    }

    protected void txt_custcode_TextChanged(object sender, EventArgs e)
    {

    }
}

