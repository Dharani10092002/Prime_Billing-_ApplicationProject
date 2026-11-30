<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="supplier.aspx.cs" Inherits="Supplier" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>supplier_page</title>
        <style type="text/css">
   h3
   {
   	text-align:center;
   /*	text-decoration:underline;*/
   	font-size:38px;
   }
   div.sub
   {
   	background-color:#FF99FF;
   
   	width:100%;
   	height:54px;
   }
   .InputRow
   {
   	line-height:29pt;
   	font-family:Verdana;
   	background-color:#FFCCFF ;
   }
   .SmallerButtonClass
   {
   	border:2px outset purple;
   	background-color: lightgoldenrodyellow;
   	color:Black;
   	width:75PX;
   	cursor:pointer;
   	height:30px;
   	margin-left:80px;
   }
   	  
    </style>
    <%--<script type="text/javascript">
        function isNumberKey(sender, evt) {
            var txt = sender.value;
            var dotcontainer = txt.split('.');
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (!(dotcontainer.length == 1 && charCode == 46) && charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }
       
    </script>--%>
  </head>
<body>
    <form id="form1" runat="server">
             <div class="sub" style="text-align:center">
        <h3>SUPPLIER</h3>
     </div>
 
    <div>
    <table style="width: 100%;">
        <tr class="InputRow">
            <td style="text-align:left">
                <asp:Label ID="lbl_supcode" runat="server" Text="Supplier code"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txt_supcode" runat="server" TabIndex="1" MaxLength="6" Width="70px"
                    style="text-align:center"></asp:TextBox>
            </td>
        </tr>

        <tr class="InputRow">
            <td style="text-align:left">
                <asp:Label ID="lbl_supname" runat="server" Text="Supplier Name"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txt_supname" runat="server" MaxLength="40"  Width="240px"
                   TabIndex="2"></asp:TextBox><span style ="color:Red; font-size:15px">*</span>  
            </td>    
        </tr>
        <tr class="InputRow">
            <td style="text-align:left">
               <asp:Label ID="lbl_supadr1" runat="server" Text="Supplier Address"></asp:Label><span style ="color:Red; font-size:15px">*</span>
            </td>
            <td>
                <asp:TextBox ID="txt_supadr1" runat="server"  style="text-align:right" Columns = "15"
                   TabIndex="3" MaxLength = "93" Width="120px"></asp:TextBox>
            </td>
        </tr>

        <tr class="InputRow">
            <td style="text-align:left">
               <asp:Label ID="lbl_supcity" runat="server" Text="Supplier city"></asp:Label>
            </td>
            <td>
               <asp:TextBox ID="txt_supcity" runat="server"  style="text-align:right" Columns = "15" 
                 MaxLength = "13" TabIndex="4" Width="120px"></asp:TextBox>
            </td>
        </tr>

        
        <tr class="InputRow">
            <td style="text-align:left">
                <asp:Label ID="suppincode" runat="server"  Text="Pincode"></asp:Label>
            </td>
            <td>
              <asp:TextBox ID="suppintext" runat="server"  style="text-align:right" Columns = "15"
                  MaxLength = "13" TabIndex="5" Width="120px"></asp:TextBox>
            </td>
        </tr>
       

        <tr class="InputRow">
            <td style="text-align:left">
                <asp:Label ID="lbl_state" runat="server" Text="State"></asp:Label><span style ="color:Red; font-size:15px">*</span>
            </td>
            <td>
                <asp:Dropdownlist ID="ddl_state" runat="server" style="width:120px;" TabIndex="6">
                </asp:Dropdownlist>
            </td>
        </tr>
         <tr class="InputRow">
                <td style="text-align:left">
                    <asp:Label ID="lbl_phno" runat="server" Text="Phone No"></asp:Label>   
                </td>
                <td>
                    <asp:TextBox ID="txt_phno" runat="server" TabIndex="9" ValidationGroup="check"  width="90px" 
                        MaxLength="10"></asp:TextBox>
                    <span style ="color:Red; font-size:15px">*</span>
                    <asp:RegularExpressionValidator ID="revphno" runat="server" Display="Dynamic" 
                        ValidationExpression="[0-9]{10}" ControlToValidate="txt_phno" 
                        ForeColor="DarkBlue" ErrorMessage="Invalid Phone No"></asp:RegularExpressionValidator>
                </td>
            </tr>

             <tr class="InputRow">
                <td>
                    <asp:Label ID="lbl_email" runat="server" Text="Email"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txt_email" runat="server"  ValidationGroup="check"  Width="350px" 
                        TabIndex="10"></asp:TextBox>
                    <span style ="color:Red; font-size:15px">*</span>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" Display="Dynamic" 
                        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                     
                        ControlToValidate="txt_Email" ForeColor="Red" ErrorMessage="Invalid email address." />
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
    <div id="gridview" >
        <asp:GridView ID="gv_supplier" runat="server" Font-Names="Arial" Font-Size ="10pt"                
                AutoGenerateColumns="False" DataKeyNames="supcode,supname,supcity,statecode,supphno" 
                BackColor="#E6E6FA" Width = "100%" OnRowCommand = "gv_supplier_RowCommand"
                BorderColor="Tan" BorderWidth="1px" CellPadding="2" ForeColor="Black" 
                GridLines="Vertical" style="text-align: center" > 
                
            <Columns>
                <asp:BoundField HeaderText="Supplier Code" DataField="supcode" ReadOnly="True" 
                    SortExpression="supcode" HeaderStyle-HorizontalAlign ="Center" 
                    HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign ="Center"  >
                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:BoundField>
                
                <asp:BoundField DataField="supname" HeaderText="Supplier Name" 
                    SortExpression="supname" HeaderStyle-HorizontalAlign="Center" 
                    HeaderStyle-Width ="15%" ItemStyle-HorizontalAlign ="Right" >
                        <HeaderStyle HorizontalAlign="Center" Width="15%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                </asp:BoundField>
                    
                <asp:BoundField DataField="supcity" HeaderText="Supplier City" 
                    SortExpression="supcity" HeaderStyle-HorizontalAlign ="Center" 
                    HeaderStyle-Width ="20%" ItemStyle-HorizontalAlign= "Center" >
                        <HeaderStyle HorizontalAlign="Center" Width="20%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:BoundField>
                    
                <asp:BoundField DataField="statecode" HeaderText="State Code" 
                    SortExpression="statecode" HeaderStyle-HorizontalAlign ="Center" 
                    HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign ="Right" >
                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:BoundField>

                <asp:BoundField DataField="supphno" HeaderText="Supplier PhNo" 
                    SortExpression="supphno" HeaderStyle-HorizontalAlign ="Center" 
                    HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign ="Right" >
                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:BoundField>
                 <asp:ButtonField CommandName = "btn_view" Text="Edit" HeaderStyle-HorizontalAlign = "Center"  
                     ItemStyle-HorizontalAlign = "Center" HeaderStyle-Width = "10%" >
                        <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:ButtonField>

               
            </Columns>
            
                <%--<FooterStyle BackColor="Tan" />
                <PagerStyle BackColor="PaleGoldenrod" ForeColor="DarkSlateBlue" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />--%>
                <HeaderStyle BackColor="#98FF98" Font-Bold="True" />
                <AlternatingRowStyle BackColor= "lightyellow" />

        </asp:GridView>
    </div>  

    </form>
</body>
</html>

  



