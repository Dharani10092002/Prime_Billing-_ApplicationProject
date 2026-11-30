<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Product.aspx.cs" Inherits="Product" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>product_page</title>
        <style type="text/css">
   h3
   {
   	text-align:center;
   	font-size:30px;
   }
   div.sub
   {
   	background-color:Pink;
   	margin-left:0%;
   	width:100%;
   	height:40px;
   }
   .InputRow
   {
   	line-height:25pt;
   	font-family:Verdana;
   	background-color:lightgrey;
   }
   .SmallerButtonClass
   {
   	border:2px outset violet;
   	background-color: lavenderblush;
   	color:Black;
   	width:75PX;
   	cursor:pointer;
   	height:30px;
   	margin-left:80px;
   }
   	  
    </style>
    <script type="text/javascript">
    function isNumberKey(sender, evt)
    {
        var txt = sender.value;
        var dotcontainer = txt.split('.');
        var charCode = (evt.which) ? evt.which : event.keyCode;
        if (!(dotcontainer.length == 1 && charCode == 46) && charCode > 31 && (charCode < 48 || charCode > 57))
            return false;
        return true;
    }

    function mathRoundForTaxes(source)
    {
        var txtBox = document.getElementById(source);
        var txt = txtBox.value;
            if (!isNaN(txt) && isFinite(txt) && txt.length != 0)
            {
            var rounded = Math.round(txt * 100) / 100;
            txtBox.value = rounded.toFixed(2);
            }
    }

    function mathRoundForTaxesstock(source) {
        var txtBox = document.getElementById(source);
        var txt = txtBox.value;
        if (!isNaN(txt) && isFinite(txt) && txt.length != 0) {
            var rounded = Math.round(txt * 100) / 100;
            txtBox.value = rounded.toFixed(3);
        }
    }
    </script>
  </head>
<body>
    <form id="form1" runat="server">
             <div class="sub" style="text-align:center">
        <h3>PRODUCT</h3>
     </div>
 
    <div>
    <table style="width: 100%;">
        <tr class="InputRow">
            <td style="text-align:left">
                <asp:Label ID="lbl_prodcode" runat="server" Text="Product Code"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txt_prodcode" runat="server" TabIndex="1" MaxLength="6" Width="70px"
                    style="text-align:center"></asp:TextBox>
            </td>
        </tr>

        <tr class="InputRow">
            <td style="text-align:left">
                <asp:Label ID="lbl_prodesc" runat="server" Text="Product Description"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txt_proddesc" runat="server" MaxLength="40"  Width="240px"
                   TabIndex="2"></asp:TextBox><span style ="color:Red; font-size:15px">*</span>  
            </td>    
        </tr>

        <tr class="InputRow">
            <td style="text-align:left">
                <asp:Label ID="lbl_uom" runat="server" Text="UOM Code"></asp:Label><span style ="color:Red; font-size:15px">*</span>
            </td>
            <td>
                <asp:Dropdownlist ID="ddl_uom" runat="server" style="width:120px;" TabIndex="3">
                </asp:Dropdownlist>
            </td>
        </tr>

        <tr class="InputRow">
            <td style="text-align:left">
               <asp:Label ID="lbl_purrate" runat="server" Text="Purchase Rate"></asp:Label><span style ="color:Red; font-size:15px">*</span>
            </td>
            <td>
                <asp:TextBox ID="txt_purrate" runat="server"  style="text-align:right" Columns = "15" 
                   TabIndex="4" MaxLength = "13" Width="120px"
                  onchange="mathRoundForTaxes(this.id);" ></asp:TextBox>
            </td>
        </tr>

        <tr class="InputRow">
            <td style="text-align:left">
               <asp:Label ID="lbl_selling" runat="server" Text="Selling Rate"></asp:Label>
            </td>
            <td>
               <asp:TextBox ID="txt_selling" runat="server"  style="text-align:right" Columns = "15" 
                 MaxLength = "13" TabIndex="5" Width="120px" 
                   onchange="mathRoundForTaxes(this.id);"></asp:TextBox>
            </td>
        </tr>

        <tr class="InputRow">
            <td style="text-align:left">
                <asp:Label ID="lbl_stock" runat="server" Visible ="false" Text="Stock"></asp:Label>
            </td>
            <td>
              <asp:TextBox ID="txt_stock" runat="server"  style="text-align:right" Columns = "15"
                  MaxLength = "13" TabIndex="6" Width="120px" Visible ="false"
                  onchange="mathRoundForTaxes(this.id);"></asp:TextBox>
            </td>
        </tr>

        <tr class="InputRow">
            <td style="text-align:left">
                <asp:Label ID="lbl_reorder_level" runat="server" Text="Reorder Level"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txt_reorder_level" runat="server"  style="text-align:right" Columns = "15" 
                    MaxLength = "13" TabIndex="7" Width="120px" 
                    onchange="mathRoundForTaxes(this.id);"></asp:TextBox>
            </td>
        </tr>
        <tr class="InputRow">
            <td style="text-align:left">
                <asp:Label ID="lbl_reorder_qty" runat="server" Text="Reorder Quantity"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txt_reorder_qty" runat="server"  style="text-align:right" Columns = "15" 
                    MaxLength = "13" TabIndex="8" Width="120px" 
                    onchange="mathRoundForTaxes(this.id);"></asp:TextBox>
            </td>
        </tr>
     <tr class="InputRow">
            <td style="text-align:left">
                <asp:Label ID="lbl_supplier" runat="server" Text="Supplier"></asp:Label>
                <span style ="color:Red; font-size:15px">*</span>
            </td>
            <td>
                <asp:Dropdownlist ID="ddl_supplier" runat="server" style="width:120px;" TabIndex="9">
                </asp:Dropdownlist>
            </td>
        </tr>     
    </table>
    </div>
    <div>
        <table align="center">
            <tr>
                <td colspan = "2" style="text-align:center; vertical-align:middle;">
                    <asp:Button ID="btn_insert" runat="server" Text="Save" TabIndex="10"  
                        CssClass ="SmallerButtonClass" onclick="btn_insert_Click"/>
                &nbsp; 
                    <asp:Button ID="btn_clear" runat="server" Text="Clear" TabIndex="13"
                        CssClass ="SmallerButtonClass" onclick="btn_clear_Click"/>        
                &nbsp;
                    <asp:Button ID="btn_update" runat="server" Text="Update" TabIndex="12"
                        CssClass ="SmallerButtonClass" onclick="btn_update_Click"/>
                &nbsp;
                    <asp:Button ID="btn_delete" runat="server" Text="Delete" TabIndex="11" 
                        CssClass ="SmallerButtonClass" onclick="btn_delete_Click" />        
                </td>
            </tr>           
        </table>
    </div>
    <div id="gridview" BorderColor="IndianRed" BorderWidth="1px" style="height: 250px; overflow: auto;">
        <asp:GridView ID="gv_product" runat="server" Font-Names="Arial" Font-Size ="10pt"                
                AutoGenerateColumns="False" DataKeyNames="prodcode,proddesc,uomcode,purrate,sellingrate,stock,reorder_level,reorder_qty" 
                BackColor="lightyellow" Width = "100%" OnRowCommand = "gv_product_RowCommand"
                BorderColor="Tan" BorderWidth="1px" CellPadding="2" ForeColor="Black" 
                GridLines="Vertical" style="text-align: center" > 
                
            <Columns>
                <asp:BoundField HeaderText="Product Code" DataField="prodcode" ReadOnly="True" 
                    SortExpression="prodcode" HeaderStyle-HorizontalAlign ="Center" 
                    HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign ="Center"  >
                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:BoundField>
                
                <asp:BoundField DataField="proddesc" HeaderText="Product Description" 
                    SortExpression="proddesc" HeaderStyle-HorizontalAlign="Center" 
                    HeaderStyle-Width ="15%" ItemStyle-HorizontalAlign ="Right" >
                        <HeaderStyle HorizontalAlign="Center" Width="15%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                </asp:BoundField>
                    
                <asp:BoundField DataField="uomcode" HeaderText="Uom Code" 
                    SortExpression="uomcode" HeaderStyle-HorizontalAlign ="Center" 
                    HeaderStyle-Width ="20%" ItemStyle-HorizontalAlign= "Center" >
                        <HeaderStyle HorizontalAlign="Center" Width="20%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:BoundField>
                    
                <asp:BoundField DataField="purrate" HeaderText="Purchase Rate" 
                    SortExpression="purrate" HeaderStyle-HorizontalAlign ="Center" 
                    HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign ="Right" >
                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:BoundField>

                <asp:BoundField DataField="sellingrate" HeaderText="selling Rate" 
                    SortExpression="sellingrate" HeaderStyle-HorizontalAlign ="Center" 
                    HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign ="Right" >
                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:BoundField>

                <asp:BoundField DataField="reorder_level" HeaderText="Reoder Level" 
                    SortExpression="reorder_level" HeaderStyle-HorizontalAlign ="Center" 
                    HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign ="Right" >
                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:BoundField>

                <asp:BoundField DataField="reorder_qty" HeaderText="Reorder Quantity" 
                    SortExpression="reorder_qty" HeaderStyle-HorizontalAlign ="Center" 
                    HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign ="Right" >
                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:BoundField>
                 
                <asp:BoundField DataField="stock" HeaderText="Stock" SortExpression="stock" Visible ="false" />
                <asp:ButtonField CommandName = "btn_view" Text="Edit" HeaderStyle-HorizontalAlign = "Center"  
                     ItemStyle-HorizontalAlign = "Center" HeaderStyle-Width = "10%" >
                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:ButtonField>
            </Columns>
            
                <%--<FooterStyle BackColor="Tan" />
                <PagerStyle BackColor="PaleGoldenrod" ForeColor="DarkSlateBlue" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />--%>
                <HeaderStyle BackColor="Tan" Font-Bold="True" />
                <AlternatingRowStyle BackColor= "lavender" />
        </asp:GridView>
    </div>  

    </form>
</body>
</html>
