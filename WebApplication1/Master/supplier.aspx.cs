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
public partial class Supplier : System.Web.UI.Page
{
    SqlCommand cmd;
    SqlConnection con;
    string ls_sql;
    SqlDataAdapter adr;
    DataTable dt;
    protected void Page_Load(object sender, EventArgs e)
    {
        adr = new SqlDataAdapter();
        con = new SqlConnection(@"Data Source = DESKTOP-0GH921J; Initial Catalog = bill_sys; User Id = sa; password = abc123");
        con.Open();
        cmd = new SqlCommand("", con);

        if (!IsPostBack)
        {
            ls_sql = "";
            ls_sql += " Select statecode, statedesc  ";
            ls_sql += " From   statedetails         ";
            ls_sql += " Order  By  statecode     ";

            f_filldropdownlist(ls_sql, ref ddl_state);

            f_viewgrid();
            NewId();
            txt_supname.Focus();
            btn_update.Enabled = false;
            btn_update.Visible = false;
            //btn_insert.Visible = true;
            btn_delete.Visible = false;
        }
    }
    private void NewId()
    {
        SqlConnection con = new SqlConnection(@"Data Source = DESKTOP-0GH921J; Initial Catalog = bill_sys; User Id = sa; password = abc123; ");
        con.Open();
        string query = " Select isnull (max(cast(supcode as int)), 0) + 1 as Id FROM supplierdetails";
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            object result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                int Id = Convert.ToInt32(result);
                txt_supcode.Text = Id.ToString();
            }
            else
            {
                txt_supcode.Text = "1";
            }
        }
        txt_supcode.Enabled = false;
        con.Close();
    }


    protected void btn_insert_Click(object sender, EventArgs e)
    {


        long ll_cnt = 0;
        if (!f_validate())
            return;

        try
        {
            ls_sql = "";
            ls_sql += " Select count(*) as cnt                               ";
            ls_sql += " From  supplierdetails                                 ";
            ls_sql += " Where  supcode  = '" + txt_supcode.Text.Trim() + "'";

            cmd.CommandText = ls_sql;

            adr.SelectCommand = cmd;
            dt = new DataTable();
            adr.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                ll_cnt = Convert.ToInt32(dt.Rows[0]["cnt"].ToString().Trim());
            }

            if (ll_cnt > 0)
            {
                ShowMessage("", "Records Already Exists");
                return;
            }
        }
        catch
        {
            ShowMessage("", "products selection failed");
            btn_clear_Click(sender, e);
            return;
        }


        //  string stockValue = string.IsNullOrEmpty(txt_stock.Text.ToString().Trim()) ? "0" : txt_stock.Text.ToString().Trim();

        ls_sql = "";
        ls_sql += "  Insert into supplierdetails                                                               ";
        ls_sql += " (                                                                                         ";
        ls_sql += "  supcode, supname, supadr1, supcity, suppincode, statecode, supphno, supemail ";
        ls_sql += " )                                                                                         ";
        ls_sql += " values                                                                                    ";
        ls_sql += "(";
        ls_sql += "  '" + txt_supcode.Text.ToString().Trim() + "'";
        ls_sql += " ,'" + txt_supname.Text.ToString().Trim() + "'";
        ls_sql += " ,'" + txt_supadr1.Text.ToString().Trim() + "'";
        ls_sql += " ,'" + txt_supcity.Text.ToString().Trim() + "'";
        ls_sql += " ," + suppintext.Text.Trim() + " ";
        ls_sql += " ,'" + ddl_state.SelectedValue.Trim() + "'";
        ls_sql += " ,'" + txt_phno.Text.ToString().Trim() + "'";
        ls_sql += " ,'" + txt_email.Text.ToString().Trim() + "'";
        ls_sql += ")";

        cmd = new SqlCommand(ls_sql, con);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch
        {
            ShowMessage("", "Insert Failed");
            return;
        }
        btn_clear_Click(sender, e);
        ShowMessage("", "Inserted Successfully");
        f_viewgrid();
        NewId();
        con.Close();
    }
    protected void btn_clear_Click(object sender, EventArgs e)
    {

        txt_supcode.Text = string.Empty;
        txt_supname.Text = string.Empty;
        txt_supadr1.Text = string.Empty;
        // txt_adr2.Text = string.Empty;
        txt_supcity.Text = string.Empty;
        suppintext.Text = string.Empty;
        ddl_state.SelectedValue = "-1";
        txt_phno.Text = string.Empty;
        txt_email.Text = string.Empty;
        txt_supcode.Enabled = false;
        btn_insert.Visible = true;
        btn_delete.Visible = false;
        btn_update.Visible = false;
        NewId();

    }
    protected void btn_update_Click(object sender, EventArgs e)
    {
        if (!f_validate())
            return;

        ls_sql = " Update supplierdetails ";
        ls_sql += " Set supname      = '" + txt_supname.Text + "'";
        ls_sql += "     ,  supadr1      = '" + txt_supadr1.Text + "'";
        ls_sql += "     ,  supcity      = '" + txt_supcity.Text + "'";
        ls_sql += "     ,  suppincode   = '" + suppintext.Text.Trim() + "'";
        ls_sql += "     ,  statecode = '" + ddl_state.SelectedValue.Trim() + "'";
        ls_sql += "     ,  supphno      = '" + txt_phno.Text + "'";
        ls_sql += "     ,  supemail     = '" + txt_email.Text + "'";
        ls_sql += " Where supcode    = '" + txt_supcode.Text + "'";



        cmd = new SqlCommand(ls_sql, con);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch
        {
            ShowMessage("", "Update Failed");
            return;
        }

        btn_clear_Click(sender, e);
        txt_supcode.Enabled = true;
        ShowMessage("", "Updated Successfully");
        f_viewgrid();
        NewId();
        btn_update.Visible = false;
        btn_insert.Visible = true;
        btn_delete.Visible = false;
        con.Close();
    }
    protected void btn_delete_Click(object sender, EventArgs e)
    {
        if (txt_supcode.Text.Trim() == "")
        {
            ShowMessage("", "Product Code Must Be Entered");
            txt_supcode.Focus();
            return;
        }
        ls_sql = "";
        ls_sql += " Delete From supplierdetails                   ";
        ls_sql += " Where supcode  = '" + txt_supcode.Text + "'";

        cmd = new SqlCommand(ls_sql, con);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch
        {
            ShowMessage("", "Delete Failed- Product found in invoice");
            return;
        }

        ShowMessage("", "Delete Successfully");
        f_viewgrid();
        btn_clear_Click(sender, e);
        NewId();
        btn_update.Visible = false;
        btn_insert.Visible = true;
        btn_delete.Visible = false;
        con.Close();

    }
    private void ShowMessage(string Message, string Title)
    {
        ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("alert('{1}', '{0}');", Message, Title), true);
    }
    protected void f_viewgrid()
    {
        ls_sql = "";
        ls_sql += " Select s.supcode, s.supname, s.supcity, s.statecode, a.statedesc, s.supphno  ";
        ls_sql += " From   supplierdetails s, statedetails a                                     ";
        ls_sql += " Where  s.statecode = a.statecode                                             ";
        ls_sql += " Order  By s.supcode                                                          ";

        cmd.CommandText = ls_sql;

        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);

        gv_supplier.SelectedIndex = -1;

        gv_supplier.DataSource = dt;
        gv_supplier.DataBind();

    }

    protected void gv_supplier_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string ls_supcode = "";
        int rowindex = 0;

        if (e.CommandName == "btn_view")
        {
          
            rowindex = Convert.ToInt32(e.CommandArgument);
            gv_supplier.SelectedIndex = rowindex;
            ls_supcode = gv_supplier.DataKeys[rowindex][0].ToString().Trim();
            ls_sql = "";
            ls_sql += " Select supcode, supname, supadr1, supcity, suppincode, statecode, supphno, supemail ";
            ls_sql += " From supplierdetails                                                                         ";
            ls_sql += " Where supcode = '" + ls_supcode + "'";
            btn_update.Visible = true;
            btn_delete.Visible = true;
            btn_insert.Visible = false;

            cmd.CommandText = ls_sql;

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
                txt_supcode.Text = dt.Rows[0]["supcode"].ToString().Trim();
                txt_supname.Text = dt.Rows[0]["supname"].ToString().Trim();
                txt_supadr1.Text = dt.Rows[0]["supadr1"].ToString().Trim();
                //  txt_adr2.Text = dt.Rows[0]["supadr2"].ToString().Trim();
                txt_supcity.Text = dt.Rows[0]["supcity"].ToString().Trim();
                suppintext.Text = dt.Rows[0]["suppincode"].ToString().Trim();
                ddl_state.SelectedValue = dt.Rows[0]["statecode"].ToString().Trim();
                txt_phno.Text = dt.Rows[0]["supphno"].ToString().Trim();
                txt_email.Text = dt.Rows[0]["supemail"].ToString().Trim();
            }

            btn_update.Enabled = true;
            txt_supcode.Enabled = false;
            con.Close();
        }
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

    protected Boolean f_validate()
    {
        if (txt_supcode.Text.Trim() == "")
        {
            ShowMessage("", "Supplier code must be Entered");
            txt_supcode.Focus();
            return false;
        }

        if (txt_supname.Text.Trim() == "")
        {
            ShowMessage("", "Supplier Name must be Entered");
            txt_supname.Focus();
            return false;
        }
        if (txt_supadr1.Text.Trim() == "")
        {
            ShowMessage("", "Address1 must be Entered");
            txt_supadr1.Focus();
            return false;
        }
        if (ddl_state.SelectedValue.Trim() == "-1")
        {
            ShowMessage("", "State must be Selected");
            ddl_state.Focus();
            return false;
        }
        if (txt_supcity.Text.Trim() == "")
        {
            ShowMessage("", "City must be Entered");
            txt_supcity.Focus();
            return false;
        }

        if (txt_phno.Text.Trim() == "")
        {
            ShowMessage("", "Phone Number must be Entered");
            txt_phno.Focus();
            return false;
        }
        return true;

    }

}


