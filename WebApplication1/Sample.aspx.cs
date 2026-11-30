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
using CrystalDecisions.CrystalReports.Engine;

public partial class Sample : System.Web.UI.Page
{
    SqlDataAdapter adr;
    SqlCommand cmd;
    SqlConnection con;
    DataTable dt;
    string ls_sql;
    protected void Page_Load(object sender, EventArgs e)
    {
        adr = new SqlDataAdapter();
        con = new SqlConnection(@"Data Source=DESKTOP-0GH921J;Initial Catalog=bill_sys; User Id=sa;password=abc123;");
        cmd = new SqlCommand("", con);
        con.Open();

        if (!IsPostBack)
        {
            ls_sql = " ";
            ls_sql += " Select purchaseno           ";
            ls_sql += " From   purchase_hdr         ";

            f_filldropdownlist(ls_sql, ref ddl_PurNo);

            this.Page.Title = "purchasereport";
        }
    }
    protected void btnview_Click(object sender, EventArgs e)
    {
        if (ddl_PurNo.SelectedValue.Trim() == "-1")
        {
            ShowMessage("please select a record from the dropdown list.");
            ddl_PurNo.Focus();
            return;
        }

        Response.Write("<script>");
        Response.Write("window.open('purchasereport.aspx','_blank')");
        Response.Write("</script>");

        //SqlConnection con = new SqlConnection(@"Data Source=primeserver;Initial Catalog=learn;User ID=prime;Password=abc1234");

        //con.Open();

        ls_sql = " ";
        ls_sql += " Select h.supcode, h.purchasedate, h.purchaseAmt, h.purchasebillno, d.slno, d.purno, d.prodcode, ";
        ls_sql += "        p.proddesc, p.uomcode, d.poqty, d.porate, s.supname,u.uomdesc                            ";
        ls_sql += " From   purchase_hdr h, purchase_dtls d, supplierdetails s, productdetails p, uomdetails u       ";
        ls_sql += " Where  h.purchaseno     = d.purno                                                               ";
        ls_sql += " And    h.supcode  = s.supcode                                                                   ";
        ls_sql += " And    d.prodcode = p.prodcode                                                                  ";
        ls_sql += " And    p.uomcode = u.uomcode                                                                    ";
        ls_sql += " And    h.purchaseno     = " + ddl_PurNo.SelectedValue.Trim() + " ";

        SqlDataAdapter da = new SqlDataAdapter(ls_sql, con);
        DataSet ds = new DataSet();
        da.Fill(ds);


        ds.WriteXmlSchema(AppDomain.CurrentDomain.BaseDirectory + "DS_purchase.xsd");
        //ReportDocument reportdocument = new ReportDocument();

        //reportdocument.Load(Server.MapPath("~/rep/cr_purchasereport.rpt"));
        //reportdocument.SetDataSource(ds.Tables[0]);
        //reportdocument.SetDatabaseLogon("", "", "DESKTOP-0GH921J", "bill_sys");
        //reportdocument.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, false, "purchase");
    }
    protected void f_filldropdownlist(string as_sql, ref DropDownList ddl)
    {
        cmd.CommandText = as_sql;

        adr.SelectCommand = cmd;
        dt = new DataTable();
        adr.Fill(dt);

        ddl_PurNo.Items.Clear();

        ddl_PurNo.Items.Add("--Select--");
        ddl_PurNo.Items[0].Value = "-1";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            ddl_PurNo.Items.Add(dt.Rows[i][0].ToString().Trim());
            ddl_PurNo.Items[i + 1].Value = dt.Rows[i][0].ToString().Trim();

        }
    }
    protected void btnclear_Click(object sender, EventArgs e)
    {
        ddl_PurNo.SelectedIndex = -1;
    }
    private void ShowMessage(string Message)
    {
        //ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("alert('{1}', '{0}');", Message, Title), true);
        ClientScript.RegisterClientScriptBlock(GetType(), Guid.NewGuid().ToString(), "<script type='text/javascript' language='javascript'> window.alert('" + Message + "');</script>");
    }
}