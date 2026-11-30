<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UOM.aspx.cs" Inherits="UOM" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>UOM_Page</title>
       <style type="text/css">
    h3
    {
   	text-align:center;
    font-size:45px;
    }
   div.sub
   {
   	background-color:#9370DB;
   	width:100%;
   	height:60px;
   }
   .InputRow
   {
   	line-height:40pt;
   	font-family:Verdana;
   	background-color:#A9A9A9;
    width:80px;
   }
   .SmallerButtonClass
   {
   	border:3px outset #67696c;
   	background-color: aquamarine ;
   	color:darkblue;
   	width:75PX;
   	cursor:pointer;
   	height:30px;
   	margin-left:80px;
   }
   </style>


</head>
<body>
    <form id="form1" runat="server">
                <div class="sub" style="text-align:center">
            <h3>UNIT  OF  MEASUREMENT</h3>
        </div> 
            <div style="text-align:center">
            <table style="width: 100%">
    
            <tr class="InputRow">
                <td style="text-align:center">
                    <asp:Label ID="lbl_uomcode" runat="server" Text="UOM Code "></asp:Label> 
                </td>
                <td style="text-align:left">
                    <asp:TextBox ID="txt_uomcode" runat="server" TabIndex="1" 
                        MaxLength="6"  Width="70px" style="text-align:center"></asp:TextBox> 
                        <span style ="color:Red; font-size:25px">*</span>  
                </td>
               
            </tr>
            <tr class="InputRow">
                <td style="text-align:center">
                    <asp:Label ID="lbl_uomdesc" runat="server" Text="UOM Description"></asp:Label>
                </td>
                <td style="text-align:left">
                    <asp:TextBox ID="txt_uomdesc" runat="server" TabIndex="2" 
                        MaxLength="30"  Width="240px"></asp:TextBox>
                        <span style ="color:Red; font-size:25px">*</span>
                </td>
               
            </tr>
        </table>
 </div>
    <div>
           <table align="center">
               <tr>
                  <td colspan = "5" style="text-align:center; vertical-align:middle;">

                        <asp:Button ID="btn_insert" TabIndex="3"
                           runat="server" Text="Save" CssClass ="SmallerButtonClass" 
                            onclick="btn_insert_Click"/>
                   &nbsp; 
                        <asp:Button ID="btn_clear" TabIndex="6"
                           runat="server" Text="Clear"  CssClass ="SmallerButtonClass" 
                            onclick="btn_clear_Click" />
                                        
                   &nbsp;
                       <asp:Button ID="btn_update" TabIndex="5"
                           runat="server" Text="Update" CssClass ="SmallerButtonClass" 
                            onclick="btn_update_Click" />
                    
                    &nbsp;
                        <asp:Button ID="btn_delete" TabIndex="4"
                            runat="server" Text="Delete" CssClass ="SmallerButtonClass"  
                             onclick="btn_delete_Click" />                              
                    </td>
                 </tr>    
           </table>
        </div>
    <div>
            <asp:GridView ID="gv_uom" runat="server" Font-Names="Arial" Font-Size ="10pt"                
                AutoGenerateColumns="False" DataKeyNames="uomcode, uomdesc" 
                BackColor="lightgreen" Width = "100%" OnRowCommand = "gv_uom_RowCommand"
                BorderColor="red" BorderWidth="3px" CellPadding="2" ForeColor="Black" 
                GridLines="Vertical"> 
                
            <Columns>
                <asp:BoundField HeaderText="UOM Code" DataField="uomcode" ReadOnly="True" 
                    SortExpression="uomcode" HeaderStyle-HorizontalAlign ="Center" HeaderStyle-Width ="10%" 
                    ItemStyle-HorizontalAlign ="Center"  />
                <asp:BoundField DataField="uomdesc" HeaderText="Description" 
                    SortExpression="UOM Description" HeaderStyle-HorizontalAlign ="Center" HeaderStyle-Width ="25%" 
                    ItemStyle-HorizontalAlign ="Center" />
                <asp:ButtonField CommandName = "btn_view" Text="Edit" HeaderStyle-HorizontalAlign = "Center" 
                    ItemStyle-HorizontalAlign = "Center" HeaderStyle-Width = "10%" />   
            </Columns>

<%--            <FooterStyle BackColor="Azure" />
            <PagerStyle BackColor="Brown" ForeColor="ButtonFace" 
                 HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#B0E0E6" ForeColor="GhostWhite" />--%>
            <HeaderStyle BackColor="#d49185" Font-Bold="True" />
            <AlternatingRowStyle BackColor= "#e6dada" />

            </asp:GridView>
    </div>  

    </form>
</body>
</html>
