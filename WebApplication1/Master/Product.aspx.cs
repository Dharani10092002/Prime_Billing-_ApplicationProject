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
public partial class Product : System.Web.UI.Page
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
        cmd = new SqlCommand("", con);

        if (!IsPostBack)
        {
            ls_sql = "";
            ls_sql += " Select uomcode, uomdesc   ";
            ls_sql += " From   uomdetails         ";
            ls_sql += " Order  By uomcode         ";

            f_filldropdownlist(ls_sql, ref ddl_uom);

            ls_sql = "";
            ls_sql += "  Select supcode, concat(supcode, '-', supname, '-', supcity)as supplierinfo    ";
            ls_sql += "  From supplierdetails             ";
            ls_sql += "  Order by supcode          ";

            f_filldropdown(ls_sql, ref ddl_supplier);

            f_viewgrid();
            NewId();
            txt_proddesc.Focus();
            btn_update.Enabled = false;
            btn_update.Visible = false;
            //btn_insert.Visible = true;
            btn_delete.Visible = false;
        }

    }
    private void NewId()
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-0GH921J;Initial Catalog=bill_sys;Persist Security Info=True;User ID=sa;Password=abc123");

        con.Open();
        //SqlCommand cmd = new SqlCommand("SELECT MAX(prodcode) + 1 as Id FROM productdetails", con);
        //txt_prodcode.Text = cmd.ExecuteScalar().ToString();

        string query = " Select isnull (max(cast(prodcode as int)), 0) + 1 as Id FROM productdetails";
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            object result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                int Id = Convert.ToInt32(result);
                txt_prodcode.Text = Id.ToString();
            }
            else
            {
                txt_prodcode.Text = "1";
            }
        }
        txt_prodcode.Enabled = false;
        con.Close();
    }
    protected void btn_insert_Click(object sender, EventArgs e)
    {
        if (!f_validate())
            return;

        long ll_cnt = 0;
        if (!f_validate())
            return;

        try
        {
            ls_sql = "";
            ls_sql += " Select count(*) as cnt                               ";
            ls_sql += " From  productdetails                                 ";
            ls_sql += " Where  prodcode  = '" + txt_prodcode.Text.Trim() + "'";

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

        string stockValue = string.IsNullOrEmpty(txt_stock.Text.ToString().Trim()) ? "0" : txt_stock.Text.ToString().Trim();

        ls_sql = "";
        ls_sql += "  Insert into productdetails                                                               ";
        ls_sql += " (                                                                                         ";
        ls_sql += "  prodcode, proddesc, uomcode, purrate, sellingrate, stock, reorder_level, reorder_qty, supplier  ";
        ls_sql += " )                                                                                         ";
        ls_sql += " values                                                                                    ";
        ls_sql += " (                                                                                         ";
        ls_sql += " '" + txt_prodcode.Text.ToString().Trim() + "'";
        ls_sql += " ,'" + txt_proddesc.Text.ToString().Trim() + "'";
        ls_sql += " ,'" + ddl_uom.SelectedValue.Trim() + "'";
        ls_sql += " , " + txt_purrate.Text.ToString().Trim() + " ";
        ls_sql += " , " + txt_selling.Text.ToString().Trim() + " ";
        ls_sql += " , " + stockValue + " ";
        ls_sql += " , " + txt_reorder_level.Text.ToString().Trim() + " ";
        ls_sql += " , " + txt_reorder_qty.Text.ToString().Trim() + " ";
        ls_sql += " , " + ddl_supplier.SelectedValue.Trim() + " ";
        ls_sql += " ) ";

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
        txt_prodcode.Text = string.Empty;
        txt_proddesc.Text = string.Empty;
        txt_purrate.Text = string.Empty;
        txt_selling.Text = string.Empty;
        txt_stock.Text = string.Empty;
        txt_reorder_level.Text = string.Empty;
        txt_reorder_qty.Text = string.Empty;
        NewId();
        btn_update.Visible = false;
        btn_insert.Visible = true;
        btn_delete.Visible = false;
        ddl_uom.SelectedIndex = -1;
        ddl_supplier.SelectedIndex = -1;
    }
    protected void btn_update_Click(object sender, EventArgs e)
    {
        if (!f_validate())
            return;

        ls_sql = "  Update productdetails ";
        ls_sql += "  Set proddesc     = '" + txt_proddesc.Text + "'";
        ls_sql += "  ,  uomcode       = '" + ddl_uom.SelectedValue.Trim() + "'";
        ls_sql += "  ,  purrate       = " + txt_purrate.Text + " ";
        ls_sql += "  ,  sellingrate   = " + txt_selling.Text + " ";
        ls_sql += "  ,  stock         = " + txt_stock.Text.Trim() + " ";
        ls_sql += "  ,  reorder_level = " + txt_reorder_level.Text.Trim() + " ";
        ls_sql += "  ,  reorder_qty   = " + txt_reorder_qty.Text.Trim() + " ";
        ls_sql += "  ,  supplier      = " + ddl_supplier.SelectedValue.Trim() + " ";
        ls_sql += " Where prodcode    = '" + txt_prodcode.Text + "'";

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
        txt_prodcode.Enabled = true;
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
        if (txt_prodcode.Text.Trim() == "")
        {
            ShowMessage("", "Product Code Must Be Entered");
            txt_prodcode.Focus();
            return;
        }
        ls_sql = "";
        ls_sql += " Delete From productdetails                   ";
        ls_sql += " Where prodcode  = '" + txt_prodcode.Text + "'";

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
        ls_sql += " Select p.prodcode, p.proddesc, p.uomcode, p.purrate, p.sellingrate, p.stock,p.reorder_level, p.reorder_qty, b.uomdesc";
        ls_sql += " From   productdetails p, uomdetails b                                           ";
        ls_sql += " Where  p.uomcode = b.uomcode                                                    ";
        ls_sql += " Order  By p.prodcode                                                            ";

        cmd.CommandText = ls_sql;

        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);

        gv_product.SelectedIndex = -1;

        gv_product.DataSource = dt;
        gv_product.DataBind();
    }
    protected void gv_product_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string ls_prodcode = "";
        int rowindex = 0;

        if (e.CommandName == "btn_view")
        {
            rowindex = Convert.ToInt32(e.CommandArgument);
            gv_product.SelectedIndex = rowindex;
            ls_prodcode = gv_product.DataKeys[rowindex][0].ToString().Trim();
            ls_sql = "";
            ls_sql += " Select prodcode, proddesc, uomcode, purrate, sellingrate, stock, reorder_level, reorder_qty";
            ls_sql += " From productdetails                                                                        ";
            ls_sql += " Where prodcode = '" + ls_prodcode + "'";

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
                txt_prodcode.Text = dt.Rows[0]["prodcode"].ToString().Trim();
                txt_proddesc.Text = dt.Rows[0]["proddesc"].ToString().Trim();
                ddl_uom.SelectedValue = dt.Rows[0]["uomcode"].ToString().Trim();
                txt_purrate.Text = dt.Rows[0]["purrate"].ToString().Trim();
                txt_selling.Text = dt.Rows[0]["sellingrate"].ToString().Trim();
                txt_stock.Text = dt.Rows[0]["stock"].ToString().Trim();

            }
            btn_update.Enabled = true;
            txt_prodcode.Enabled = false;
            btn_update.Visible = true;
            btn_insert.Visible = false;
            btn_delete.Visible = true;

            con.Close();
        }
    }
    protected void f_filldropdownlist(string as_sql, ref DropDownList ddl)
    {
        cmd.CommandText = as_sql;

        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);

        ddl_uom.Items.Clear();

        ddl_uom.Items.Add("--Select--");
        ddl_uom.Items[0].Value = "-1";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            ddl_uom.Items.Add(dt.Rows[i][0].ToString().Trim());
            ddl_uom.Items[i + 1].Value = dt.Rows[i][0].ToString().Trim();
            ddl_uom.Items[i + 1].Text = dt.Rows[i][1].ToString().Trim();
        }
    }
    protected void f_filldropdown(string as_sql, ref DropDownList ddl)
    {
        cmd.CommandText = as_sql;
        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);

        ddl_supplier.Items.Clear();

        ddl_supplier.Items.Add("--Select--");
        ddl_supplier.Items[0].Value = "-1";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            string supcode = dt.Rows[i]["supcode"].ToString().Trim();
            string supdesc = dt.Rows[i]["supplierinfo"].ToString().Trim();
            ddl_supplier.Items.Add(new ListItem(supdesc, supcode));
        }
    }
    protected Boolean f_validate()
    {
        if (txt_prodcode.Text.Trim() == "")
        {
            ShowMessage("", "Product Code must be Entered");
            txt_prodcode.Focus();
            return false;
        }
        if (ddl_uom.Text.Trim() == "")
        {
            ShowMessage("", "uom must be Entered");
            txt_prodcode.Focus();
            return false;
        }
        if (txt_proddesc.Text.Trim() == "")
        {
            ShowMessage("", "Product Description must be Entered");
            txt_proddesc.Focus();
            return false;
        }
        if (txt_purrate.Text.Trim() == "")
        {
            ShowMessage("", "Purchase Rate must be Entered");
            txt_purrate.Focus();
            return false;
        }

        if (txt_selling.Text.Trim() == "")
        {
            ShowMessage("", "Selling Rate must be Entered");
            txt_selling.Focus();
            return false;
        }

        if (txt_reorder_level.Text.Trim() == "")
        {
            ShowMessage("", "level must be Entered");
            txt_reorder_level.Focus();
            return false;
        }
        if (txt_reorder_qty.Text.Trim() == "")
        {
            ShowMessage("", "quantity must be Entered");
            txt_reorder_qty.Focus();
            return false;
        }
        if (ddl_supplier.Text.Trim() == "")
        {
            ShowMessage("", "supplier must be Entered");
            txt_prodcode.Focus();
            return false;
        }
        return true;
    }
}