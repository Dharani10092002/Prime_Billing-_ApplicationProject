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
using System.Globalization;
using System.Text.RegularExpressions;

public partial class SalesBill : System.Web.UI.Page
{
    SqlCommand cmd;
    SqlConnection con;
    string ls_sql;
    SqlDataAdapter da;
    DataTable dt;
    SqlDataReader dr;

    protected void Page_Load(object sender, EventArgs e)
    {
        da = new SqlDataAdapter();
        con = new SqlConnection(@"Data Source=DESKTOP-0GH921J;Initial Catalog=bill_sys;Persist Security Info=True;User ID=sa;Password=abc123");
        con.Open();
        cmd = new SqlCommand("", con);

        //txt_BillDate.Text = DateTime.Now.ToString("dd-MM-yyyy");
        //txt_BillDate.Text = DateTime.Now.ToShortDateString();
        //DateTime currentDate = DateTime.Now;     
        //txtBillDate.Text = currentDate.ToString();
        txt_BillNo.Enabled = true;

        if (txt_cusname.Text.Trim() == "" && txt_BillDate.Text.Trim() == "" && txt_cusname.Text.Trim() == "")
        {
            btn_update.Visible = false;
            btn_delete.Visible = false;
        }
        else
        {
            btn_update.Visible = true;
            btn_delete.Visible = true;
        }
        if (!IsPostBack)
        {

            ls_sql = "";
            ls_sql += " Select custcode  ";
            ls_sql += " From   customer  ";
            ls_sql += " Order  By custcode  ";

            f_filldropdownlist(ls_sql, ref ddl_cuscode);
            //txtBillDate.Text = DateTime.Now.ToShortDateString();

            ddl_cuscode.Focus();
            SetInitialRow();
            btn_clear_Click(sender, e);
            btn_update.Enabled = false;
            btn_delete.Attributes.Add("onclick", "javascript:return Confirmationbox()");

            con.Close();
            LoadBillNo();
        }

    }
    protected void LoadBillNo()
    {
        int a;
        con.Open();
        string constr = con.ConnectionString;
        SqlCommand cmd = new SqlCommand(constr);
        string query = "Select Max(billno) from bill_hdr";
        cmd = new SqlCommand(query, con);
        dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            string val = dr[0].ToString();
            if (val == "")
            {
                txt_BillNo.Text = "1";
            }
            else
            {
                a = Convert.ToInt32(dr[0].ToString());
                a = a + 1;
                txt_BillNo.Text = a.ToString();
            }
        }
        con.Close();
    }
    protected void DeleteRecord(int prodcode)
    {
        SqlCommand com = new SqlCommand("delete from bill_dtls where prodcode = txt_prodcode ", con);
        com.Parameters.AddWithValue("txt_prodcode", prodcode);
        con.Open();
        com.ExecuteNonQuery();
        con.Close();
    }
    protected void Button_delete_click(object sender, EventArgs e)
    {
        btn_view.Visible = true;
        btn_delete.Visible = false;
        btn_insert.Visible = true;
        btn_update.Visible = false;
        btn_clear.Visible = true;
        for (int i = 0; i < gv_bill_dtls.Rows.Count; i++)
        {
            CheckBox chkdel = (CheckBox)gv_bill_dtls.Rows[i].FindControl("chkdelete");

            if (chkdel.Checked == true)
            {
                TextBox txt_prodcode = (TextBox)gv_bill_dtls.Rows[i].FindControl("txt_prodcode");

                ls_sql = "";
                ls_sql += " Delete from bill_dtls ";
                ls_sql += " Where billno = '" + txt_BillNo.Text + "'";
                ls_sql += " And   prodcode = '" + txt_prodcode.Text.Trim() + "'";

                cmd = new SqlCommand(ls_sql, con);

                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch
                {
                    ShowMessage("Delete failed");
                    return;
                }
            }
        }
        ShowMessage("Deleted successfully");
        btn_clear_Click(sender, e);
        f_retrivedetail();
    }
    protected void ddl_cuscode_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        ls_sql = " ";
        ls_sql += " Select custname";
        ls_sql += " From   customer";
        ls_sql += " Where  custcode = '" + ddl_cuscode.SelectedValue.Trim() + "'";

        da = new SqlDataAdapter(ls_sql, con);
        dt = new DataTable();
        da.Fill(dt);

        if (dt.Rows.Count > 0)
        {
            txt_cusname.Text = dt.Rows[0]["custname"].ToString().Trim();
        }
    }
    protected void cusname()
    {
        ls_sql = " ";
        ls_sql += " Select custname";
        ls_sql += " From   customer";
        ls_sql += " Where  custcode = '" + ddl_cuscode.SelectedValue.Trim() + "'";

        da = new SqlDataAdapter(ls_sql, con);
        dt = new DataTable();
        da.Fill(dt);

        if (dt.Rows.Count > 0)
        {
            txt_cusname.Text = dt.Rows[0]["custname"].ToString().Trim();
        }
    }
    protected void txt_prodcode_TextChanged(object sender, EventArgs e)
    {

        int i = int.Parse(gv_bill_dtls.Rows.Count.ToString());
        i = i - 1;
        TextBox txt_prodcode = (TextBox)gv_bill_dtls.Rows[i].Cells[2].FindControl("txt_prodcode");

        if (txt_prodcode.Text == "")
        {
            TextBox txt_proddesc = (TextBox)gv_bill_dtls.Rows[i].Cells[3].FindControl("txt_prodesc");
            txt_proddesc.Text = "";
            TextBox txt_uomdesc = (TextBox)gv_bill_dtls.Rows[i].Cells[4].FindControl("txt_uomdesc");
            txt_uomdesc.Text = "";
            // TextBox txt_stock = (TextBox)gv_bill_dtls.Rows[i].Cells[5].FindControl("txt_stock");
            // txt_stock.Text = "";
            TextBox txt_BillRate = (TextBox)gv_bill_dtls.Rows[i].Cells[7].FindControl("txt_BillRate");
            txt_BillRate.Text = "";
            gv_bill_dtls.Rows[i].Cells[0].Focus();
            return;
        }

        ls_sql = " ";
        ls_sql += " Select p.prodcode,p.proddesc,p.uomcode, u.uomdesc,p.sellingrate";
        ls_sql += " From   productdetails p, uomdetails u";
        ls_sql += " Where  p.uomcode  = u.uomcode   ";
        ls_sql += " And    p.prodcode = '" + txt_prodcode.Text.Trim() + "'";

        da = new SqlDataAdapter(ls_sql, con);
        dt = new DataTable();
        da.Fill(dt);

        if (dt.Rows.Count <= 0)
        {
            ShowMessage("Product Code Needed");
            txt_prodcode.Text = "";
            return;
        }

        if (dt.Rows.Count > 0)
        {

            TextBox txt_proddesc = (TextBox)gv_bill_dtls.Rows[i].Cells[3].FindControl("txt_proddesc");
            txt_proddesc.Text = dt.Rows[0]["proddesc"].ToString().Trim();
            TextBox txt_uomdesc = (TextBox)gv_bill_dtls.Rows[i].Cells[4].FindControl("txt_uomdesc");
            txt_uomdesc.Text = dt.Rows[0]["uomdesc"].ToString().Trim();
            //TextBox txt_stock = (TextBox)gv_bill_dtls.Rows[i].Cells[5].FindControl("txt_stock");
            //txt_stock.Text = dt.Rows[0]["stock"].ToString().Trim();
            TextBox txt_BillRate = (TextBox)gv_bill_dtls.Rows[i].Cells[7].FindControl("txt_BillRate");
            txt_BillRate.Text = dt.Rows[0]["sellingrate"].ToString().Trim();
            gv_bill_dtls.Rows[i].Cells[1].Focus();
        }
        btn_update.Enabled = true;
    }
    protected void btn_insert_Click(object sender, EventArgs e)
    {
        //con.Open();
        if (!f_validate())
            return;

        txt_BillDate.Text = DateTime.Now.ToShortDateString();
        DateTime dt_BillDate = DateTime.Parse(txt_BillDate.Text);
        string ls_BillDate = dt_BillDate.ToString("yyyy-MM-dd");

        ls_sql = " ";
        ls_sql = "  Insert into bill_hdr(billno, billdt, cuscode, billamt)";
        ls_sql += " Values( ";
        ls_sql += "  " + txt_BillNo.Text.Trim() + " ";
        ls_sql += " , '" + ls_BillDate + "'";
        ls_sql += " , '" + ddl_cuscode.SelectedValue.Trim() + "'";
        //ls_sql += " , '" + txt_cusname.Text.ToString().Trim() + "'";
        ls_sql += " ,  " + decimal.Parse(txt_BillAmount.Text.Trim().Equals(string.Empty) ? "0" : txt_BillAmount.Text.Trim()) + " ";
        //ls_sql += " , 'A'  ";
        ls_sql += " ) ";

        cmd = new SqlCommand(ls_sql, con);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch
        {
            ShowMessage("Insert Failed");
            return;
        }

        int rowIndex = 0;

        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            if (dtCurrentTable.Rows.Count > 0)
            {
                for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                {
                    long ll_slno = Convert.ToInt32(gv_bill_dtls.Rows[rowIndex].Cells[0].Text);

                    TextBox txt_prodcode = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[2].FindControl("txt_prodcode");
                    TextBox txt_proddesc = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[3].FindControl("txt_proddesc");
                    TextBox txt_uomdesc = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[4].FindControl("txt_uomdesc");
                    // TextBox txt_stock = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[5].FindControl("txt_stock");
                    TextBox txt_BillQty = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[6].FindControl("txt_BillQty");
                    TextBox txt_BillRate = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[7].FindControl("txt_BillRate");
                    TextBox txt_Amount = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[8].FindControl("txt_Amount");

                    ls_sql = " ";
                    ls_sql += " Insert into bill_dtls(slno, billno, prodcode, qty, rate)";
                    ls_sql += " values (";
                    ls_sql += "  " + ll_slno.ToString();
                    ls_sql += " , " + txt_BillNo.Text.Trim() + " ";
                    ls_sql += " , '" + txt_prodcode.Text.Trim() + "' ";
                    ls_sql += " , " + decimal.Parse(txt_BillQty.Text.Trim().Equals(string.Empty) ? "0" : txt_BillQty.Text.Trim()) + " ";
                    ls_sql += " , " + decimal.Parse(txt_BillRate.Text.Trim().Equals(string.Empty) ? "0" : txt_BillRate.Text.Trim()) + " ";
                    //ls_sql += " , " + decimal.Parse(txt_Amount.Text.Trim().Equals(string.Empty) ? "0" : txt_Amount.Text.Trim()) + " ";
                    ls_sql += " ) ";

                    SqlCommand cmd2 = new SqlCommand(ls_sql, con);
                    try
                    {
                        cmd2.ExecuteNonQuery();
                    }
                    catch (Exception)
                    {
                        ShowMessage("Insert Failed-bill dtls");
                        return;
                    }
                    /*ls_sql = " ";
                    ls_sql += " Update  product";
                    ls_sql += " Set  stock = stock + " + decimal.Parse(txtPurQty.Text.Trim().Equals(string.Empty) ? "0" : txtPurQty.Text.Trim()) + ", ";
                  //  ls_sql += " pstock = pstock + " + decimal.Parse(txtPurQty.Text.Trim().Equals(string.Empty) ? "0" : txtPurQty.Text.Trim()) + " ";
                    ls_sql += " Where productcode = '" + txt_prodcode.Text.Trim() + "'";

                    SqlCommand cmd3 = new SqlCommand(ls_sql, con);
                    try
                    {
                        cmd3.ExecuteNonQuery();
                    }
                    catch (Exception)
                    {
                        ShowMessage("Stock Update failed ");
                        return;
                    }*/

                    rowIndex++;
                }
                btn_update.Enabled = true;
            }

        }
        gv_bill_dtls.DataSource = null;
        gv_bill_dtls.DataBind();

        ShowMessage("Inserted Successfully");

        btn_clear_Click(sender, e);

        SetInitialRow();
        con.Close();
    }
    private void ShowMessage(string Message)
    {
        ClientScript.RegisterClientScriptBlock(GetType(), Guid.NewGuid().ToString(), "<script type='text/javascript' language='javascript'> window.alert('" + Message + "');</script>");
    }
    protected void f_filldropdownlist(string as_sql, ref DropDownList ddl)
    {
        cmd.CommandText = as_sql;

        da.SelectCommand = cmd;
        dt = new DataTable();
        da.Fill(dt);

        ddl_cuscode.Items.Clear();

        ddl_cuscode.Items.Add("--Select--");
        ddl_cuscode.Items[0].Value = "-1";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            //ddl_cuscode.Items.Add(dt.Rows[i][0].ToString().Trim());
            //ddl_cuscode.Items[i + 1].Value = dt.Rows[i][0].ToString().Trim();
            //string custcode = dt.Rows[i]["custcode"].ToString().Trim();
            //string custdesc = dt.Rows[i]["customerinfo"].ToString().Trim();

            //ddl_cuscode.Items.Add(new ListItem(custcode, custdesc));
            ddl_cuscode.Items.Add(dt.Rows[i][0].ToString().Trim());
            ddl_cuscode.Items[i + 1].Value = dt.Rows[i][0].ToString().Trim();


        }
    }
    private void SetInitialRow()
    {
        dt = new DataTable();

        DataRow dr = null;

        dt.Columns.Add(new DataColumn("slno", typeof(string)));
        dt.Columns.Add(new DataColumn("Column1", typeof(string)));
        dt.Columns.Add(new DataColumn("Column2", typeof(string)));
        dt.Columns.Add(new DataColumn("Column3", typeof(string)));
        dt.Columns.Add(new DataColumn("Column4", typeof(string)));
        dt.Columns.Add(new DataColumn("Column5", typeof(string)));
        dt.Columns.Add(new DataColumn("Column6", typeof(string)));
        dt.Columns.Add(new DataColumn("Column7", typeof(string)));

        dr = dt.NewRow();
        dr["slno"] = 1;
        dr["Column1"] = string.Empty;
        dr["Column2"] = string.Empty;
        dr["Column3"] = string.Empty;
        dr["Column4"] = string.Empty;
        dr["Column5"] = string.Empty;
        dr["Column6"] = string.Empty;
        dr["Column7"] = string.Empty;

        dt.Rows.Add(dr);
        ViewState["CurrentTable"] = dt;
        gv_bill_dtls.DataSource = dt;
        gv_bill_dtls.DataBind();
    }
    private void AddNewRowToGrid()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;
            if (dtCurrentTable.Rows.Count > 0)
            {
                for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                {
                    TextBox txt_prodcode = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[2].FindControl("txt_prodcode");
                    TextBox txt_proddesc = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[3].FindControl("txt_proddesc");
                    TextBox txt_uomdesc = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[4].FindControl("txt_uomdesc");
                    //  TextBox txt_stock = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[5].FindControl("txt_stock");
                    TextBox txt_BillQty = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[6].FindControl("txt_BillQty");
                    TextBox txt_BillRate = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[7].FindControl("txt_BillRate");
                    TextBox txt_Amount = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[8].FindControl("txt_Amount");

                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["slno"] = i + 1;
                    dtCurrentTable.Rows[i - 1]["Column1"] = txt_prodcode.Text;
                    dtCurrentTable.Rows[i - 1]["Column2"] = txt_proddesc.Text;
                    dtCurrentTable.Rows[i - 1]["Column3"] = txt_uomdesc.Text;
                    //  dtCurrentTable.Rows[i - 1]["Column4"] = txt_stock.Text;
                    dtCurrentTable.Rows[i - 1]["Column5"] = txt_BillQty.Text;
                    dtCurrentTable.Rows[i - 1]["Column6"] = txt_BillRate.Text;
                    dtCurrentTable.Rows[i - 1]["Column7"] = txt_Amount.Text;
                    rowIndex++;
                }
                dtCurrentTable.Rows.Add(drCurrentRow);
                ViewState["CurrentTable"] = dtCurrentTable;
                gv_bill_dtls.DataSource = dtCurrentTable;
                gv_bill_dtls.DataBind();
            }
        }
        else
        {
            Response.Write("ViewState is null");
        }
        SetPreviousData();
    }
    private void SetPreviousData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    TextBox txt_prodcode = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[2].FindControl("txt_prodcode");
                    TextBox txt_proddesc = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[3].FindControl("txt_proddesc");
                    TextBox txt_uomdesc = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[4].FindControl("txt_uomdesc");
                    //  TextBox txt_stock = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[5].FindControl("txt_stock");
                    TextBox txt_BillQty = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[6].FindControl("txt_BillQty");
                    TextBox txt_BillRate = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[7].FindControl("txt_BillRate");
                    TextBox txt_Amount = (TextBox)gv_bill_dtls.Rows[rowIndex].Cells[8].FindControl("txt_Amount");


                    txt_prodcode.Text = dt.Rows[i]["Column1"].ToString();
                    txt_proddesc.Text = dt.Rows[i]["Column2"].ToString();
                    txt_uomdesc.Text = dt.Rows[i]["Column3"].ToString();
                    //  txt_stock.Text = dt.Rows[i]["Column4"].ToString();
                    txt_BillQty.Text = dt.Rows[i]["Column5"].ToString();
                    txt_BillRate.Text = dt.Rows[i]["Column6"].ToString();
                    txt_Amount.Text = dt.Rows[i]["Column7"].ToString();
                    rowIndex++;
                }
            }
        }
    }
    protected void btn_clear_Click(object sender, EventArgs e)
    {
        txt_BillDate.Text = string.Empty;
        txt_cusname.Text = string.Empty;

        btn_view.Visible = true;
        btn_delete.Visible = false;
        btn_insert.Visible = true;
        btn_update.Visible = false;
        btn_clear.Visible = true;
        txt_BillDate.Text = DateTime.Now.ToShortDateString();

        ddl_cuscode.SelectedIndex = -1;
        txt_BillNo.Enabled = true;

        gv_bill_dtls.DataSource = null;
        gv_bill_dtls.DataBind();

        SetInitialRow();
        txt_BillAmount.Text = null;

        //gv_bill_dtls.Rows[0].Cells[1].Focus();

        ls_sql = "";
        ls_sql += " Select isnull(max(billno),0) + 1 as billno ";
        ls_sql += " From   bill_hdr ";

        da = new SqlDataAdapter(ls_sql, con);
        dt = new DataTable();
        da.Fill(dt);

        if (dt.Rows.Count > 0)
        {
            txt_BillNo.Text = dt.Rows[0]["billno"].ToString().Trim();
        }
    }
    protected void txt_BillDate_TextChanged(object sender, EventArgs e)
    {
        if (!txt_BillDate.Text.Trim().Equals(string.Empty))
        {
            if (!f_validatedate(txt_BillDate.Text))
            {
                ShowMessage("Invalid Date");
                txt_BillDate.Text = string.Empty;
                return;
            }
        }
    }
    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid();
        btn_update.Enabled = true;
    }
    protected void btn_delete_Click(object sender, EventArgs e)
    {
        ls_sql = " Delete from bill_hdr";
        ls_sql += " Where billno='" + txt_BillNo.Text + "'";

        cmd = new SqlCommand(ls_sql, con);
        try
        {
            cmd.ExecuteNonQuery();
        }

        catch
        {
            ShowMessage("Delete failed");
            return;
        }
        ls_sql = " Delete from bill_dtls ";
        ls_sql += " Where billno='" + txt_BillNo.Text + "'";
        cmd = new SqlCommand(ls_sql, con);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch
        {
            ShowMessage("Delete failed");
            return;
        }
        for (int j = 0; j < gv_bill_dtls.Rows.Count; j++)
        {
            TextBox txt_prodcode = (TextBox)gv_bill_dtls.Rows[j].Cells[2].FindControl("txt_prodcode");
            TextBox txt_proddesc = (TextBox)gv_bill_dtls.Rows[j].Cells[3].FindControl("txt_proddesc");
            TextBox txt_BillQty = (TextBox)gv_bill_dtls.Rows[j].Cells[6].FindControl("txt_BillQty");

            /*ls_sql = "";
            ls_sql += " Update  product ";
            ls_sql += " Set  stock  = stock - " + decimal.Parse(txtPurQty.Text.Trim().Equals(string.Empty) ? "0" : txtPurQty.Text.Trim()) + " ,";
           // ls_sql += " pstock = pstock - " + decimal.Parse(txtPurQty.Text.Trim().Equals(string.Empty) ? "0" : txtPurQty.Text.Trim()) + " ";
            ls_sql += " Where  productcode = '" + txt_prodcode.Text.Trim() + "'";

            SqlCommand cmd3 = new SqlCommand(ls_sql, con);
            try
            {
                cmd3.ExecuteNonQuery();
            }
            catch (Exception)
            {
                ShowMessage("Stock Updation Failed");
                return;
            }*/
        }
        btn_clear_Click(sender, e);
        con.Close();
    }
    protected void btn_view_Click(object sender, EventArgs e)
    {
        ls_sql = " ";
        ls_sql += " Select billno, billdt, cuscode, billamt ";
        ls_sql += " From   bill_hdr ";
        ls_sql += " Where  billno = " + txt_BillNo.Text + " ";

        da = new SqlDataAdapter(ls_sql, con);
        dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count == 0)
        {
            ShowMessage("No Record - Please Enter The BillNo to edit");
            return;
        }
        btn_update.Visible = true;
        btn_delete.Visible = true;
        btn_insert.Visible = false;
        btn_clear.Visible = true;
        if (dt.Rows.Count > 0)
        {
            DateTime d_BillDate = Convert.ToDateTime(dt.Rows[0]["billdt"].ToString().Trim());
            txt_BillDate.Text = DateTime.Now.ToShortDateString();

            string ls_BillDate = d_BillDate.ToString("yyyy-MM-dd");

            txt_BillNo.Text = dt.Rows[0]["billno"].ToString().Trim();
            txt_BillDate.Text = ls_BillDate;
            ddl_cuscode.SelectedValue = dt.Rows[0]["cuscode"].ToString().Trim();
            //txt_cusname.Text = dt.Rows[0]["cusname"].ToString().Trim();
            txt_BillAmount.Text = dt.Rows[0]["billamt"].ToString().Trim();
        }

        f_retrivedetail();
        btn_update.Enabled = true;
        txt_BillNo.Enabled = false;
        f_calc();
        con.Close();
    }
    protected void f_retrivedetail()
    {
        ls_sql = " ";
        ls_sql += " Select d.slno, d.billno,d.prodcode, p.proddesc, d.qty, d.rate,";
        ls_sql += " u.uomdesc, p.sellingrate, ";
        ls_sql += " (d.qty * d.rate) as amount  ";
        ls_sql += " from bill_dtls d, productdetails p, uomdetails u";
        ls_sql += " Where  d.prodcode = p.prodcode";
        ls_sql += " And  p.uomcode  = u.uomcode";
        ls_sql += " And  d.billno   = " + txt_BillNo.Text.Trim();

        SqlDataAdapter da1 = new SqlDataAdapter(ls_sql, con);
        DataTable dt1 = new DataTable();
        da1.Fill(dt1);

        gv_bill_dtls.DataSource = dt1;
        gv_bill_dtls.DataBind();

        for (int j = 0; j < gv_bill_dtls.Rows.Count; j++)
        {
            TextBox txt_prodcode = (TextBox)gv_bill_dtls.Rows[j].Cells[2].FindControl("txt_prodcode");
            txt_prodcode.Text = dt1.Rows[j]["prodcode"].ToString().Trim();
            TextBox txt_proddesc = (TextBox)gv_bill_dtls.Rows[j].Cells[3].FindControl("txt_proddesc");
            txt_proddesc.Text = dt1.Rows[j]["proddesc"].ToString().Trim();
            TextBox txt_uomdesc = (TextBox)gv_bill_dtls.Rows[j].Cells[4].FindControl("txt_uomdesc");
            txt_uomdesc.Text = dt1.Rows[j]["uomdesc"].ToString().Trim();
            // TextBox txt_stock = (TextBox)gv_bill_dtls.Rows[j].Cells[5].FindControl("txt_stock");
            // txt_stock.Text = dt1.Rows[j]["stock"].ToString().Trim();
            TextBox txt_BillQty = (TextBox)gv_bill_dtls.Rows[j].Cells[6].FindControl("txt_BillQty");
            txt_BillQty.Text = dt1.Rows[j]["qty"].ToString().Trim();
            TextBox txt_BillRate = (TextBox)gv_bill_dtls.Rows[j].Cells[7].FindControl("txt_BillRate");
            txt_BillRate.Text = dt1.Rows[j]["rate"].ToString().Trim();
            TextBox txt_amount = (TextBox)gv_bill_dtls.Rows[j].Cells[8].FindControl("txt_Amount");
            txt_amount.Text = dt1.Rows[j]["amount"].ToString().Trim();

            gv_bill_dtls.Rows[j].Cells[1].Focus();

        }
    }
    protected Boolean f_validate()
    {
        TextBox txt_proddesc = (TextBox)gv_bill_dtls.Rows[0].Cells[3].FindControl("txt_proddesc");
        TextBox txt_BillQty = (TextBox)gv_bill_dtls.Rows[0].Cells[6].FindControl("txt_BillQty");
        TextBox txt_BillRate = (TextBox)gv_bill_dtls.Rows[0].Cells[7].FindControl("txt_BillRate");


        if (ddl_cuscode.Text.Trim() == "")
        {
            ShowMessage("Customer Code Needed");
            ddl_cuscode.Focus();
            return false;
        }
        if (txt_proddesc.Text.Trim() == "")
        {
            ShowMessage("Product Desc Needed");
            txt_proddesc.Focus();
            return false;
        }
        if (txt_BillRate.Text.Trim() == "")
        {
            ShowMessage("Rate Needed");
            txt_BillRate.Focus();
            return false;
        }
        if (txt_BillQty.Text.Trim() == "")
        {
            ShowMessage("Qty Needed");
            txt_BillQty.Focus();
            return false;
        }
        return true;
    }
    private bool f_validatedate(string ls_date)
    {
        try
        {
            DateTime apptdate = Convert.ToDateTime(ls_date);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
    protected void btn_update_Click(object sender, EventArgs e)
    {
        btn_view.Visible = true;
        btn_delete.Visible = false;
        btn_insert.Visible = true;
        btn_update.Visible = false;
        btn_clear.Visible = true;

        DateTime dt_BillDate = DateTime.Parse(txt_BillDate.Text);

        txt_BillDate.Text = DateTime.Now.ToShortDateString();

        string ls_billdate = dt_BillDate.ToString("yyyy-MM-dd");

        ls_sql = " ";
        ls_sql = " Update bill_hdr ";
        ls_sql += " Set billdt ='" + ls_billdate + "'";
        ls_sql += " , cuscode ='" + ddl_cuscode.SelectedValue.Trim() + "'";
        ls_sql += " , billamt ='" + txt_BillAmount.Text + "'";
        ls_sql += " Where  billno  ='" + txt_BillNo.Text + "'";

        cmd = new SqlCommand(ls_sql, con);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch
        {
            ShowMessage("Update Failed");
            return;
        }

        txt_BillNo.Enabled = true;
        f_updatedetails();

        ShowMessage("Update Sucessfully");
        btn_clear_Click(sender, e);
        SetInitialRow();

        con.Close();
    }
    protected void f_updatedetails()
    {
        for (int j = 0; j < gv_bill_dtls.Rows.Count; j++)
        {

            TextBox txt_prodcode = (TextBox)gv_bill_dtls.Rows[j].Cells[2].FindControl("txt_prodcode");
            TextBox txt_proddesc = (TextBox)gv_bill_dtls.Rows[j].Cells[3].FindControl("txt_proddesc");
            TextBox txt_BillQty = (TextBox)gv_bill_dtls.Rows[j].Cells[6].FindControl("txt_BillQty");
            TextBox txt_BillRate = (TextBox)gv_bill_dtls.Rows[j].Cells[7].FindControl("txt_BillRate");
            //TextBox txt_Amount = (TextBox)gv_bill_dtls.Rows[j].Cells[8].FindControl("txt_Amount");

            ls_sql = " ";
            ls_sql += " Update bill_dtls ";
            ls_sql += " Set  qty    = " + decimal.Parse(txt_BillQty.Text.Trim().Equals(string.Empty) ? "0" : txt_BillQty.Text.Trim()) + " ";
            ls_sql += " ,    rate   = " + decimal.Parse(txt_BillRate.Text.Trim().Equals(string.Empty) ? "0" : txt_BillRate.Text.Trim()) + " ";
            //ls_sql += " ,    amt    = " + decimal.Parse(txt_Amount.Text.Trim().Equals(string.Empty) ? "0" : txt_Amount.Text.Trim()) + " ";
            ls_sql += " Where  billno = '" + txt_BillNo.Text.Trim() + "'";
            ls_sql += " And  prodcode = '" + txt_prodcode.Text.Trim() + " ' ";


            cmd = new SqlCommand(ls_sql, con);
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch
            {
                ShowMessage("Update Failed");
                return;
            }

        }

    }
    protected void txt_BillQty_TextChanged(object sender, EventArgs e)
    {
        f_calculate();
        btn_update.Enabled = true;
    }
    protected void f_calculate()
    {
        decimal lc_totamt = 0;

        int i = int.Parse(gv_bill_dtls.Rows.Count.ToString());
        i = i - 1;

        TextBox txt_BillQty = (TextBox)gv_bill_dtls.Rows[i].Cells[6].FindControl("txt_BillQty");
        TextBox txt_BillRate = (TextBox)gv_bill_dtls.Rows[i].Cells[7].FindControl("txt_BillRate");
        TextBox txt_Amount = (TextBox)gv_bill_dtls.Rows[i].Cells[8].FindControl("txt_Amount");
        decimal lc_amount = (decimal.Parse(txt_BillQty.Text) * decimal.Parse(txt_BillRate.Text));
        txt_Amount.Text = lc_amount.ToString();

        for (int j = 0; j < gv_bill_dtls.Rows.Count; j++)
        {
            txt_Amount = (TextBox)gv_bill_dtls.Rows[j].Cells[8].FindControl("txt_Amount");
            lc_totamt += decimal.Parse(txt_Amount.Text);
        }
        txt_BillAmount.Text = lc_totamt.ToString();
    }
    protected void f_calc()
    {
        decimal lc_totamt = 0;

        for (int i = 0; i < gv_bill_dtls.Rows.Count; i++)
        {
            TextBox txt_BillQty = (TextBox)gv_bill_dtls.Rows[i].Cells[6].FindControl("txt_BillQty");
            TextBox txt_BillRate = (TextBox)gv_bill_dtls.Rows[i].Cells[7].FindControl("txt_BillRate");
            TextBox txt_Amount = (TextBox)gv_bill_dtls.Rows[i].Cells[8].FindControl("txt_Amount");
            decimal lc_amount = (decimal.Parse(txt_BillQty.Text) * decimal.Parse(txt_BillRate.Text));
            txt_BillAmount.Text = lc_amount.ToString();
            lc_totamt += decimal.Parse(txt_Amount.Text);
        }
        txt_BillAmount.Text = lc_totamt.ToString();
    }
    //protected void txt_amount_TextChanged(object sender, EventArgs e)
    //{

    //}
    protected void gv_bill_dtls_SelectedIndexChanged1(object sender, EventArgs e)
    {

    }

}

