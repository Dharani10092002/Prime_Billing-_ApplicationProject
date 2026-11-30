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



public partial class Purchasebill : System.Web.UI.Page
    {
    SqlCommand cmd;
    SqlConnection con;
    DataTable dt;
    string ls_sql;
    //long il_cnt = 0;
    decimal lc_qty = 0;

    SqlDataReader dr;
    SqlDataAdapter adr;

    protected void Page_Load(object sender, EventArgs e)
        {
        adr = new SqlDataAdapter();
        con = new SqlConnection(@"Data Source=DESKTOP-0GH921J;Initial Catalog=bill_sys; User Id=sa;password=abc123;");
        cmd = new SqlCommand("", con);
        con.Open();

        //txt_PurDate.Text = DateTime.Now.ToShortDateString();
        //txtpurchasedate.Text = DateTime.Now.ToShortDateString();
        txt_PurBillNo.Enabled = true;

        if (txt_PurDate.Text.Trim() == "" || btn_insert.Visible == true)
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
            ls_sql += "  Select supcode, concat(supcode, '-', supname, '-', supcity)as supplierinfo    ";
            ls_sql += "  From supplierdetails      ";
            ls_sql += "  Order by supcode          ";

            f_filldropdownlist(ls_sql, ref ddl_supcode);
            //txt_PurDate.Text = DateTime.Now.ToShortDateString();

            txt_PurNo.Focus();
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
        string query = "Select Max(purchasebillno) from purchase_hdr";
        SqlCommand cmd = new SqlCommand(constr);
        cmd = new SqlCommand(query, con);
        dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            string val = dr[0].ToString();
            if (val == "")
            {
                txt_PurBillNo.Text = "1";
            }
            else
            {
                a = Convert.ToInt32(dr[0].ToString());
                a = a + 1;
                txt_PurBillNo.Text = a.ToString();
            }
        }
        con.Close();
    }
    protected void DeleteRecord(int prodcode)
    {
        SqlCommand com = new SqlCommand("delete from purchase_dtls where procode = txt_prodcode ", con);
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
        for (int i = 0; i < gv_purchase_dtl.Rows.Count; i++)
        {

            CheckBox chkdel = (CheckBox)gv_purchase_dtl.Rows[i].FindControl("chkdelete");

            if (chkdel.Checked == true)
            {
                TextBox txt_prodcode = (TextBox)gv_purchase_dtl.Rows[i].FindControl("txt_prodcode");

                ls_sql = "";
                ls_sql += " Delete from purchase_dtls ";
                ls_sql += " Where purno = '" + txt_PurNo.Text + "'";
                ls_sql += " And   procode = '" + txt_prodcode.Text.Trim() + "'";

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
    protected void ddl_SupCode_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        //ls_sql = " ";
        //ls_sql += " Select supname";

        //ls_sql += " From   supplierdetails";
        //ls_sql += " Where  supcode = '" + ddl_supcode.SelectedValue.Trim() + "'";

        //SqlDataAdapter sdr = new SqlDataAdapter(ls_sql, con);
        //DataTable dt = new DataTable();
        //sdr.Fill(dt);

        //if (dt.Rows.Count > 0)
        //{
        //    txt_SupName.Text = dt.Rows[0]["supname"].ToString().Trim();
        //}

        Supname();
    }
    protected void Supname()
    {
        ls_sql = " ";
        ls_sql += " Select supname ";
        ls_sql += " From   supplierdetails ";
        ls_sql += " Where  supcode = '" + ddl_supcode.SelectedValue.Trim() + "'";

        adr = new SqlDataAdapter(ls_sql, con);
        dt = new DataTable();
        adr.Fill(dt);

        if (dt.Rows.Count > 0)
        {
            txt_SupName.Text = dt.Rows[0]["supname"].ToString().Trim();
        }
    }
    protected void txt_prodcode_TextChanged(object sender, EventArgs e)
    {

        int i = int.Parse(gv_purchase_dtl.Rows.Count.ToString());
        i = i - 1;

        TextBox txt_prodcode = (TextBox)gv_purchase_dtl.Rows[i].Cells[2].FindControl("txt_prodcode");
        if (txt_prodcode.Text == "")
        {
            TextBox txt_proddesc = (TextBox)gv_purchase_dtl.Rows[i].Cells[3].FindControl("txt_proddesc");
            txt_proddesc.Text = "";
            TextBox txt_uomdesc = (TextBox)gv_purchase_dtl.Rows[i].Cells[4].FindControl("txt_uomdesc");
            txt_uomdesc.Text = "";
            // TextBox txt_Stock = (TextBox)gv_purchase_dtl.Rows[i].Cells[5].FindControl("txtStock");
            // txt_Stock.Text = "";
            TextBox txt_PurRate = (TextBox)gv_purchase_dtl.Rows[i].Cells[7].FindControl("txt_PurRate");
            txt_PurRate.Text = "";
            gv_purchase_dtl.Rows[i].Cells[0].Focus();
            return;
        }

        ls_sql = " ";
        ls_sql += " Select p.prodcode,p.proddesc,p.uomcode, u.uomdesc,p.purrate";
        ls_sql += " From   productdetails p, uomdetails u";
        ls_sql += " Where  p.uomcode  = u.uomcode   ";
        ls_sql += " And    p.prodcode = '" + txt_prodcode.Text.Trim() + "'";

        SqlDataAdapter sdr = new SqlDataAdapter(ls_sql, con);
        DataTable dt = new DataTable();
        sdr.Fill(dt);

        if (dt.Rows.Count <= 0)
        {
            ShowMessage(" Product code Need ");
            txt_prodcode.Text = "";
            return;
        }

        if (dt.Rows.Count > 0)
        {
            TextBox txt_proddesc = (TextBox)gv_purchase_dtl.Rows[i].Cells[3].FindControl("txt_proddesc");
            txt_proddesc.Text = dt.Rows[0]["proddesc"].ToString().Trim();
            TextBox txt_uomdesc = (TextBox)gv_purchase_dtl.Rows[i].Cells[4].FindControl("txt_uomdesc");
            txt_uomdesc.Text = dt.Rows[0]["uomdesc"].ToString().Trim();
            TextBox txt_PurRate = (TextBox)gv_purchase_dtl.Rows[i].Cells[7].FindControl("txt_PurRate");
            txt_PurRate.Text = dt.Rows[0]["purrate"].ToString().Trim();
            gv_purchase_dtl.Rows[i].Cells[1].Focus();
        }
        btn_update.Enabled = true;
    }
    protected void btn_insert_Click1(object sender, EventArgs e)
    {
        if (!f_validate())
            return;

        txt_PurDate.Text = DateTime.Now.ToShortDateString();
        DateTime dt_purchasedate = DateTime.Parse(txt_PurDate.Text);
        string ls_purchasedate = dt_purchasedate.ToString("yyyy-MM-dd");


        ls_sql = " ";
        ls_sql = "  Insert into purchase_hdr(purchaseno, purchasebillno, purchasedate, supcode,purchaseAmt)";
        ls_sql += " Values( ";
        ls_sql += "  " + txt_PurNo.Text.Trim() + " ";
        ls_sql += " , " + txt_PurBillNo.Text.Trim() + "";
        ls_sql += " , '" + ls_purchasedate + "'";
        ls_sql += " , '" + ddl_supcode.SelectedValue.Trim() + "'";
        //ls_sql += " , '" + txt_SupName.Text.ToString().Trim() + "'";
        ls_sql += " ,  " + decimal.Parse(txt_PurAmt.Text.Trim().Equals(string.Empty) ? "0" : txt_PurAmt.Text.Trim()) + " ";
        // ls_sql += " , 'A'  ";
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
                    long ll_slno = Convert.ToInt32(gv_purchase_dtl.Rows[rowIndex].Cells[0].Text);
                    TextBox txt_prodcode = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[2].FindControl("txt_prodcode");
                    TextBox txt_proddesc = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[3].FindControl("txt_proddesc");
                    TextBox txt_uomdesc = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[4].FindControl("txt_uomdesc");
                    TextBox txt_qty = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[6].FindControl("txt_qty");
                    TextBox txt_PurRate = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[7].FindControl("txt_PurRate");
                    TextBox txt_amount = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[8].FindControl("txt_amount");


                    ls_sql = " ";
                    ls_sql += " Insert into purchase_dtls(slno, purno, prodcode, poqty, porate)";
                    ls_sql += " values ( ";
                    ls_sql += " " + ll_slno.ToString();
                    ls_sql += " , " + txt_PurNo.Text.Trim() + " ";
                    ls_sql += " ,'" + txt_prodcode.Text.Trim() + "' ";
                    ls_sql += " , " + decimal.Parse(txt_qty.Text.Trim().Equals(string.Empty) ? "0" : txt_qty.Text.Trim()) + " ";
                    ls_sql += " , " + decimal.Parse(txt_PurRate.Text.Trim().Equals(string.Empty) ? "0" : txt_PurRate.Text.Trim()) + " ";

                    ls_sql += " ) ";

                    SqlCommand cmd2 = new SqlCommand(ls_sql, con);
                    try
                    {
                        cmd2.ExecuteNonQuery();
                    }
                    catch (Exception)
                    {
                        ShowMessage("Insert Failed");
                        return;
                    }
                    
                    rowIndex++;
                }
                btn_update.Enabled = true;
            }
        }
        gv_purchase_dtl.DataSource = null;
        gv_purchase_dtl.DataBind();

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
        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);

        ddl_supcode.Items.Clear();

        ddl_supcode.Items.Add("--Select--");
        ddl_supcode.Items[0].Value = "-1";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            string supcode = dt.Rows[i]["supcode"].ToString().Trim();
            string supdesc = dt.Rows[i]["supplierinfo"].ToString().Trim();

            ddl_supcode.Items.Add(new ListItem(supdesc, supcode));

            //ddl_supcode.Items.Add(dt.Rows[i][0].ToString().Trim());
            //ddl_supcode.Items[i + 1].Value = dt.Rows[i][0].ToString().Trim();

        }
    }
    private void SetInitialRow()
    {
        DataTable dt = new DataTable();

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
        gv_purchase_dtl.DataSource = dt;
        gv_purchase_dtl.DataBind();
    }
    private void AddNewRowToGrid()
    {
        int rowIndex = 0;

        //if (!f_validate())
        //   return;

        if (ViewState["CurrentTable"] != null)
        {

            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;
            if (dtCurrentTable.Rows.Count > 0)
            {
                for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                {

                    TextBox txt_prodcode = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[2].FindControl("txt_prodcode");
                    TextBox txt_proddesc = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[3].FindControl("txt_proddesc");
                    TextBox txt_uomdesc = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[4].FindControl("txt_uomdesc");                  
                    TextBox txt_qty = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[6].FindControl("txt_qty");
                    TextBox txt_PurRate = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[7].FindControl("txt_PurRate");
                    TextBox txt_amount = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[8].FindControl("txt_amount");

                    drCurrentRow = dtCurrentTable.NewRow();

                    drCurrentRow["slno"] = i + 1;
                    dtCurrentTable.Rows[i - 1]["Column1"] = txt_prodcode.Text;
                    dtCurrentTable.Rows[i - 1]["Column2"] = txt_proddesc.Text;
                    dtCurrentTable.Rows[i - 1]["Column3"] = txt_uomdesc.Text;
                    //  dtCurrentTable.Rows[i - 1]["Column4"] = txt_stock.Text;
                    dtCurrentTable.Rows[i - 1]["Column5"] = txt_qty.Text;
                    dtCurrentTable.Rows[i - 1]["Column6"] = txt_PurRate.Text;
                    dtCurrentTable.Rows[i - 1]["Column7"] = txt_amount.Text;
                    rowIndex++;

                }

                dtCurrentTable.Rows.Add(drCurrentRow);
                ViewState["CurrentTable"] = dtCurrentTable;
                gv_purchase_dtl.DataSource = dtCurrentTable;
                gv_purchase_dtl.DataBind();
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

                    TextBox txt_prodcode = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[2].FindControl("txt_prodcode");
                    TextBox txt_proddesc = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[3].FindControl("txt_proddesc");
                    TextBox txt_uomdesc = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[4].FindControl("txt_uomdesc");
                    // TextBox txt_stock = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[5].FindControl("txt_stock");
                    TextBox txt_qty = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[6].FindControl("txt_qty");
                    TextBox txt_PurRate = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[7].FindControl("txt_PurRate");
                    TextBox txt_amount = (TextBox)gv_purchase_dtl.Rows[rowIndex].Cells[8].FindControl("txt_amount");


                    txt_prodcode.Text = dt.Rows[i]["Column1"].ToString();
                    txt_proddesc.Text = dt.Rows[i]["Column2"].ToString();
                    txt_uomdesc.Text = dt.Rows[i]["Column3"].ToString();
                    //  txt_stock.Text = dt.Rows[i]["Column4"].ToString();
                    txt_qty.Text = dt.Rows[i]["Column5"].ToString();
                    txt_PurRate.Text = dt.Rows[i]["Column6"].ToString();
                    txt_amount.Text = dt.Rows[i]["Column7"].ToString();

                    rowIndex++;

                }
            }
        }
    }
    //protected void txt_PurDate_OnTextChanged(object sender, EventArgs e)
    //{
    //    if (!txt_PurDate.Text.Trim().Equals(string.Empty))
    //    {
    //        if (!f_validatedate(txt_PurDate.Text))
    //        {
    //            ShowMessage("Invalid Date");
    //            txt_PurDate.Text = string.Empty;
    //            return;
    //        }
    //    }
    //}
    protected void btn_clear_Click(object sender, EventArgs e)
    {
        txt_PurNo.Text = string.Empty;
        txt_PurDate.Text = string.Empty;
        txt_PurBillNo.Text = string.Empty;

        txt_PurDate.Enabled = false;
        btn_view.Visible = true;
        btn_delete.Visible = false;
        btn_insert.Visible = true;
        btn_update.Visible = false;
        btn_clear.Visible = true;
        txt_PurDate.Text = DateTime.Now.ToShortDateString();

        ddl_supcode.SelectedIndex = -1;
        txt_PurNo.Enabled = true;

        gv_purchase_dtl.DataSource = null;
        gv_purchase_dtl.DataBind();

        SetInitialRow();
        txt_PurAmt.Text = null;

        gv_purchase_dtl.Rows[0].Cells[1].Focus();

        ls_sql = " ";
        ls_sql += " Select isnull(max(purchaseno),0) + 1 as purchaseno    ";
        ls_sql += " From   purchase_hdr                                   ";

        SqlDataAdapter sdr = new SqlDataAdapter(ls_sql, con);
        DataTable dt = new DataTable();
        sdr.Fill(dt);

        if (dt.Rows.Count > 0)
        {
            txt_PurNo.Text = dt.Rows[0]["purchaseno"].ToString().Trim();
        }

    }
    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid();
        btn_update.Enabled = true;
    }
    protected void btn_delete_Click(object sender, EventArgs e)
    {
        ls_sql = " Delete from purchase_hdr           ";
        ls_sql += " Where purchaseno='" + txt_PurNo.Text + "'";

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
        ls_sql = " Delete from purchase_dtls            ";
        ls_sql += " Where purno='" + txt_PurNo.Text + "'";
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

        for (int j = 0; j < gv_purchase_dtl.Rows.Count; j++)
        {
            TextBox txt_prodcode = (TextBox)gv_purchase_dtl.Rows[j].Cells[2].FindControl("txt_prodcode");
            TextBox txt_proddesc = (TextBox)gv_purchase_dtl.Rows[j].Cells[3].FindControl("txt_proddesc");
            TextBox txt_qty = (TextBox)gv_purchase_dtl.Rows[j].Cells[6].FindControl("txt_qty");
        }
        ShowMessage("Deleted successfully");
        btn_clear_Click(sender, e);
        con.Close();
    }
    protected void btn_view_Click(object sender, EventArgs e)
    {
        ls_sql = " ";
        ls_sql += " Select purchaseno, purchasedate, supcode, purchasebillno, purchaseAmt ";
        ls_sql += " From   purchase_hdr                                                            ";
        ls_sql += " Where  purchaseno = " + txt_PurNo.Text + " ";

        SqlDataAdapter sdr = new SqlDataAdapter(ls_sql, con);
        DataTable dt = new DataTable();
        sdr.Fill(dt);

        if (dt.Rows.Count == 0)
        {
            ShowMessage("No Record - Please Enter The Purchase Number to edit");
            return;
        }

        btn_update.Visible = true;
        btn_delete.Visible = true;
        btn_insert.Visible = false;
        btn_clear.Visible = true;
        if (dt.Rows.Count > 0)
        {
            DateTime d_proddate = Convert.ToDateTime(dt.Rows[0]["purchasedate"].ToString().Trim());
            txt_PurDate.Text = DateTime.Now.ToShortDateString();

            string ls_proddate = d_proddate.ToString("yyyy-MM-dd");

            txt_PurNo.Text = dt.Rows[0]["purchaseno"].ToString().Trim();
            txt_PurDate.Text = ls_proddate;

            ddl_supcode.SelectedValue = dt.Rows[0]["supcode"].ToString().Trim();
            txt_PurBillNo.Text = dt.Rows[0]["purchasebillno"].ToString().Trim();
            txt_PurAmt.Text = dt.Rows[0]["purchaseAmt"].ToString().Trim();
        }

        f_retrivedetail();
        btn_update.Enabled = true;
        txt_PurNo.Enabled = false;
        f_calc();
        con.Close();
    }
    protected void f_retrivedetail()
    {
        ls_sql = " ";
        ls_sql += " Select d.purno, d.slno, d.prodcode, p.proddesc, d.poqty, d.porate,";
        ls_sql += "        u.uomdesc, p.purrate  ";
        ls_sql += " From purchase_dtls d, productdetails p, uomdetails u";
        ls_sql += " Where  d.prodcode = p.prodcode";
        ls_sql += " And  p.uomcode  = u.uomcode";
        ls_sql += " And  d.purno    = " + txt_PurNo.Text.Trim();

        SqlDataAdapter sdr1 = new SqlDataAdapter(ls_sql, con);
        DataTable dt1 = new DataTable();
        sdr1.Fill(dt1);

        gv_purchase_dtl.DataSource = dt1;
        gv_purchase_dtl.DataBind();

        for (int j = 0; j < gv_purchase_dtl.Rows.Count; j++)
        {
            TextBox txt_prodcode = (TextBox)gv_purchase_dtl.Rows[j].Cells[2].FindControl("txt_prodcode");
            txt_prodcode.Text = dt1.Rows[j]["prodcode"].ToString().Trim();
            TextBox txt_proddesc = (TextBox)gv_purchase_dtl.Rows[j].Cells[3].FindControl("txt_proddesc");
            txt_proddesc.Text = dt1.Rows[j]["proddesc"].ToString().Trim();
            TextBox txt_uomdesc = (TextBox)gv_purchase_dtl.Rows[j].Cells[4].FindControl("txt_uomdesc");
            txt_uomdesc.Text = dt1.Rows[j]["uomdesc"].ToString().Trim();
            TextBox txt_qty = (TextBox)gv_purchase_dtl.Rows[j].Cells[6].FindControl("txt_qty");
            txt_qty.Text = dt1.Rows[j]["poqty"].ToString().Trim();
            //TextBox txt_stock = (TextBox)gv_purchase_dtl.Rows[j].Cells[5].FindControl("txt_stock");
            //txt_stock.Text = dt1.Rows[j]["stock"].ToString().Trim();
            TextBox txt_PurRate = (TextBox)gv_purchase_dtl.Rows[j].Cells[7].FindControl("txt_PurRate");
            txt_PurRate.Text = dt1.Rows[j]["purrate"].ToString().Trim();
            gv_purchase_dtl.Rows[j].Cells[1].Focus();
        }
    }
    protected Boolean f_validate()
    {
        TextBox txt_proddesc = (TextBox)gv_purchase_dtl.Rows[0].Cells[3].FindControl("txt_proddesc");
        TextBox txt_qty = (TextBox)gv_purchase_dtl.Rows[0].Cells[6].FindControl("txt_qty");
        TextBox txt_PurRate = (TextBox)gv_purchase_dtl.Rows[0].Cells[7].FindControl("txt_PurRate");

        if (txt_PurNo.Text.Trim() == "")
        {
            ShowMessage("Purchase Number Needed");
            txt_PurNo.Focus();
            return false;
        }
        if (txt_PurBillNo.Text.Trim() == "")
        {
            ShowMessage("Purchase BillNo Needed");
            txt_PurBillNo.Focus();
            return false;
        }
        if (txt_PurDate.Text.Trim() == "")
        {
            ShowMessage("Purchase Bill Date Needed");
            txt_PurDate.Focus();
            return false;
        }
        if (txt_SupName.Text.Trim() == "")
        {
            ShowMessage("Supplier Code Needed");
            ddl_supcode.Focus();
            return false;
        }
        if (txt_proddesc.Text.Trim() == "")
        {
            ShowMessage("Product Name Needed");
            txt_proddesc.Focus();
            return false;
        }
        if (txt_PurRate.Text.Trim() == "")
        {
            ShowMessage("Purchase Rate Needed");
            txt_PurRate.Focus();
            return false;
        }
        if (txt_qty.Text.Trim() == "")
        {
            ShowMessage("Quantity Needed");
            txt_qty.Focus();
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

        if (!f_validate())
            return;

        DateTime dt_purchasedate = DateTime.Parse(txt_PurDate.Text);

        txt_PurDate.Enabled = false;
        txt_PurDate.Text = DateTime.Now.ToShortDateString();

        string ls_purchasedate = dt_purchasedate.ToString("yyyy-MM-dd");


        ls_sql = " ";
        ls_sql = " Update purchase_hdr                                                ";
        ls_sql += "    Set purchasedate    ='" + ls_purchasedate + "'";
        ls_sql += "     ,  supcode         ='" + ddl_supcode.SelectedValue.Trim() + "'";
        ls_sql += "     ,  purchasebillno  ='" + txt_PurBillNo.Text + "'";
        ls_sql += "     ,  purchaseAmt     ='" + txt_PurAmt.Text + "'";
        ls_sql += " Where  purchaseno      ='" + txt_PurNo.Text + "'";

        cmd = new SqlCommand(ls_sql, con);
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch
        {
            ShowMessage("Update Failed - purchase_hdr");
            return;
        }

        txt_PurNo.Enabled = true;

        f_updatedetails();
        ShowMessage("Update Sucessfully");
        btn_clear_Click(sender, e);
        con.Close();
    }
    protected void f_updatedetails()
    {
        for (int j = 0; j < gv_purchase_dtl.Rows.Count; j++)
        {
            TextBox txt_prodcode = (TextBox)gv_purchase_dtl.Rows[j].Cells[2].FindControl("txt_prodcode");
            TextBox txt_proddesc = (TextBox)gv_purchase_dtl.Rows[j].Cells[3].FindControl("txt_proddesc");
            TextBox txt_qty = (TextBox)gv_purchase_dtl.Rows[j].Cells[6].FindControl("txt_qty");
            TextBox txt_PurRate = (TextBox)gv_purchase_dtl.Rows[j].Cells[7].FindControl("txt_PurRate");


            ls_sql = " ";
            ls_sql += " Update purchase_dtls                                                        ";
            ls_sql += " Set    poqty    = " + decimal.Parse(txt_qty.Text.Trim().Equals(string.Empty) ? "0" : txt_qty.Text.Trim()) + " ";
            ls_sql += "     ,  porate   = " + decimal.Parse(txt_PurRate.Text.Trim().Equals(string.Empty) ? "0" : txt_PurRate.Text.Trim()) + " ";
            ls_sql += " Where  purno     = '" + txt_PurNo.Text.Trim() + "'";
            ls_sql += " And    prodcode = '" + txt_prodcode.Text.Trim() + " ' ";

            cmd = new SqlCommand(ls_sql, con);
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch
            {
                ShowMessage("Update Failed - purchase_dtls");
                return;
            }
           
        }
    }
    protected void txt_qty_TextChanged(object sender, EventArgs e)
    {
        f_calculate();
        btn_update.Enabled = true;
    }
    protected void f_calculate()
    {
        decimal lc_totamt = 0, lc_qty = 0;

        int i = int.Parse(gv_purchase_dtl.Rows.Count.ToString());
        i = i - 1;

        TextBox txt_qty = (TextBox)gv_purchase_dtl.Rows[i].Cells[6].FindControl("txt_qty");
        TextBox txt_PurRate = (TextBox)gv_purchase_dtl.Rows[i].Cells[7].FindControl("txt_PurRate");
        TextBox txt_amount = (TextBox)gv_purchase_dtl.Rows[i].Cells[8].FindControl("txt_amount");

        decimal lc_amount = (decimal.Parse(txt_qty.Text) * decimal.Parse(txt_PurRate.Text));

        txt_amount.Text = lc_amount.ToString();

        for (int j = 0; j < gv_purchase_dtl.Rows.Count; j++)
        {
            txt_amount = (TextBox)gv_purchase_dtl.Rows[j].Cells[8].FindControl("txt_amount");
            lc_totamt += decimal.Parse(txt_amount.Text);
        }

        txt_PurAmt.Text = lc_totamt.ToString();
    }
    protected void f_calc()
    {
        decimal lc_totamt = 0;

        for (int i = 0; i < gv_purchase_dtl.Rows.Count; i++)
        {
            TextBox txt_qty = (TextBox)gv_purchase_dtl.Rows[i].Cells[6].FindControl("txt_qty");
            TextBox txt_PurRate = (TextBox)gv_purchase_dtl.Rows[i].Cells[7].FindControl("txt_PurRate");
            TextBox txt_amount = (TextBox)gv_purchase_dtl.Rows[i].Cells[8].FindControl("txt_amount");

            decimal lc_amount = (decimal.Parse(txt_qty.Text) * decimal.Parse(txt_PurRate.Text));

            txt_amount.Text = lc_amount.ToString();

            lc_totamt += decimal.Parse(txt_amount.Text.Trim());

        }
        txt_PurAmt.Text = lc_totamt.ToString();
    }
    protected void txt_amount_TextChanged(object sender, EventArgs e)
    {

    }
    protected void gv_purchase_dtl_SelectedIndexChanged1(object sender, EventArgs e)
    {

    }


}
    
