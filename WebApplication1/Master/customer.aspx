<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="customer.aspx.cs" Inherits="customer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title >customer_page</title>
    <script type="text/javascript">
//function allowOnlyNumber(evt)
//{
//  var charCode = (evt.which) ? evt.which : event.keyCode
//  if (charCode > 31 && (charCode < 48 || charCode  > 57) && (charCode <= 8 || charCode  > 46))
//     alert(" You can enter only characters 0 to 9 ");
//    return false;
//  return true;
//}

function isNumberKey(sender, evt) {
    var txt = sender.value;
    var dotcontainer = txt.split('.');
    var charCode = (evt.which) ? evt.which : event.keyCode;
    if (!(dotcontainer.length == 1 && charCode == 46) && charCode > 31 && (charCode < 48 || charCode > 57))
        return false;

    return true;
}

function ValidatePhoneNo() {
   if ((event.keyCode > 47 && event.keyCode < 58) || event.keyCode == 43 || event.keyCode == 32|| event.keycode == 8 || event.keyCode == 45)
   return event.returnValue;
   return event.returnValue = '';
    }



    </script>
  <style type="text/css">
   
  div.main
    {
     background-color:inherit;
     margin-left: 0%;
        width:100%;
        height:40px;
    }
  h3
    {
     text-align:center;
  color:White;
  font-size:32px;
  text-decoration:"";
      }
    div.sub
    {
    background-color:Navy;
     margin-left: 0%;
        width:100%;
        height:35px;
    }
    .InputRow
     {
/*#bcbdbd  #ECE5E5 #EAE8E8*/
  background-color:#F4F1F1; /*#F2F6FB; /*#EAEFF9;#E3E9F3;*/
  line-height:20pt;
  font-family:Arial;
     }
   .SmallerButtonClass  
      {
          border: 1px outset #67696c;
          background-color :#D3D3D3;
          color: black;
          width  :75px;
          cursor : pointer;
      }
      div.ssub
    {
  background-color:#5F9EA0;
    margin-left: 0%;
       width:100%;
       height:40px;
  }
  .required
  {
  color:Red;
  font-size:14px;
  }
 
      .style1
      {
          height: 31px;
      }
 
      .style2
      {
          height: 33px;
      }
 
    </style>
    
  

</head>
<body>
    <form id="form1" runat="server">
       
                <div class="sub" style="text-align:center">
           <h3>CUSTOMER</h3>
        </div>
    <div>
    <table style="width: 100%;">
        <tr class="InputRow">
            <td style="text-align:left">
               <asp:Label ID="lbl_custcode" runat="server" Text="Customer Code"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txt_custcode" runat="server" MaxLength="6" Width="92px"
                    TabIndex = "10" style="text-align:center;"
                    ontextchanged="txt_custcode_TextChanged" Enabled="True"></asp:TextBox>
            <span class="required">*</span>
            </td>
           
        </tr>
        <tr class="InputRow">
          <td style="text-align:left" class="style1">
            <asp:Label ID="lbl_custname" runat="server" Text="Customer Name"></asp:Label>
          </td>
           
          <td class="style1">
              <asp:TextBox ID="txt_custname" runat="server" MaxLength="40" TabIndex = "20" Width="300px"></asp:TextBox>  
          <span class="required">*</span>
          </td>
           
        </tr>
        <tr class="InputRow">
            <td style="text-align:left">
                <asp:Label ID="lbl_adr1" runat="server" Text="Address1"></asp:Label>
               
            </td>
            <td>
               <asp:TextBox ID="txt_adr1" runat="server" Width="290px" MaxLength="40"
                    TabIndex = "30"></asp:TextBox>  
           <span class="required">*</span>
            </td>
           
         </tr>
          <tr class="InputRow">
            <td style="text-align:left">
               <asp:Label ID="lbl_adr2" runat="server" Text="Address2"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txt_adr2" runat="server" Width="290px" MaxLength="40"
                    TabIndex = "40"></asp:TextBox>
               
            </td>
           </tr>
                   <tr class="InputRow">
               <td style="text-align:left">
                   <asp:Label ID="lbl_city" runat="server" Text="City"></asp:Label>
               </td>
               <td>
                   <asp:TextBox ID="txt_city" runat="server" MaxLength="40" TabIndex = "60"
                       Width="290px"></asp:TextBox>
               <span class="required">*</span>
               </td>
           </tr>
           <tr class="InputRow">
               <td style="text-align:left" class="style2">
                   <asp:Label ID="lbl_pin" runat="server" Text="Pincode"></asp:Label>
               </td>
               <td class="style2">
                   <asp:TextBox ID="txt_pin" runat="server" Width="127px" MaxLength="6" TabIndex = "70" OnKeyPress="return isNumberKey(this, event);"></asp:TextBox>
               </td>
           </tr>
               
               <tr class="InputRow">
                  <td style="text-align:left">
                     <asp:Label ID="lbl_state" runat="server" Text="State"></asp:Label>
                  </td>
                  <td>
                     <asp:Dropdownlist ID="ddl_state" runat="server" style="width:150px" TabIndex="80">
                       
                        </asp:Dropdownlist>
                 <span class="required">*</span>
                  </td>
               </tr>
          <tr class="InputRow">
          <td style="text-align:left" class="style1">
                <asp:Label ID="lbl_phno" runat="server" Text="Phone No">
                </asp:Label>
          </td>
          <td class="style1">
            <asp:TextBox ID="txt_phno" runat="server" MaxLength="20" ValidationGroup="check" TabIndex="90" onkeypress="return ValidatePhoneNo()" >
            </asp:TextBox>
         <span class="required">*</span>
          </td>
          </tr>
          <tr class="InputRow">
          <td style="text-align:left">
            <asp:Label ID="lbl_email" runat="server" Text="Email"></asp:Label>
          </td>
          <td>
             <asp:TextBox ID="txt_email" runat="server" Width="248px" TabIndex="100"></asp:TextBox>
           <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" Display="Dynamic" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                ControlToValidate="txt_Email" ForeColor="Red" ErrorMessage="Invalid email address." />
          </td>
          </tr>
    </table>
    </div>
    <div class="ssub">
           <table align="center">
               <tr>
                  <td colspan = "2" style="text-align:center; vertical-align:middle;">
                        <asp:Button ID="btn_insert" runat="server" Text="Save" TabIndex="110"  
                         CssClass ="SmallerButtonClass" onclick="btn_insert_Click"/>
                   &nbsp;
                        <asp:Button ID="btn_clear" TabIndex="150"
                           runat="server" Text="Clear"  CssClass ="SmallerButtonClass"
                    
                            onclick="btn_clear_Click" />
                       
                       
                   &nbsp
                       <asp:Button ID="btn_update" TabIndex="130"
                           runat="server" Text="Update" onclick="btn_update_Click"
                           CssClass ="SmallerButtonClass" />
                   
                    &nbsp
                        <asp:Button ID="btn_delete" runat="server" Text="Delete" TabIndex="120"
                                    CssClass ="SmallerButtonClass" onclick="btn_delete_Click" />
                       
                       
                    </td>
                 </tr>
                       
           </table>
       </div>
     <div id="gridview" BorderColor="IndianRed" BorderWidth="1px" style="height: 250px; overflow: auto;">
        <asp:GridView ID="gv_customer" runat="server" Font-Names="Arial" Font-Size ="10pt"                
                AutoGenerateColumns="False" DataKeyNames="custcode,custname,city,statecode,phno"
                BackColor="LightGoldenrodYellow" Width = "100%" OnRowCommand = "gv_customer_RowCommand"
                BorderColor="gray" BorderWidth="1px" CellPadding="2" ForeColor="black"
                GridLines="Vertical" >
               
            <Columns>
                <asp:BoundField HeaderText="Customer Code" DataField="custcode" ReadOnly="True"
                    SortExpression="custcode" HeaderStyle-HorizontalAlign ="Center"
                    HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign ="Center"  >
<HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>

<ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:BoundField>
                <asp:BoundField DataField="custname" HeaderText="Customer Name"
                    SortExpression="Customer Name" HeaderStyle-HorizontalAlign ="Center"
                    HeaderStyle-Width ="25%" ItemStyle-HorizontalAlign ="Left" >
<HeaderStyle HorizontalAlign="Center" Width="25%"></HeaderStyle>

<ItemStyle HorizontalAlign="Left"></ItemStyle>
                </asp:BoundField>
                    <asp:BoundField DataField="city" HeaderText="City"
                    SortExpression="city" HeaderStyle-HorizontalAlign ="Center"
                    HeaderStyle-Width ="15%" ItemStyle-HorizontalAlign ="Left" >
<HeaderStyle HorizontalAlign="Center" Width="15%"></HeaderStyle>

<ItemStyle HorizontalAlign="Left"></ItemStyle>
                </asp:BoundField>
                    <asp:BoundField DataField="statecode" HeaderText="State"
                    SortExpression="statecode" HeaderStyle-HorizontalAlign ="Center"
                    HeaderStyle-Width ="10%" ItemStyle-HorizontalAlign ="Center" >
                    <HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>


                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:BoundField>
             <asp:BoundField DataField="statedesc" HeaderText="Description"
                    SortExpression="statedesc" HeaderStyle-HorizontalAlign ="Center"
                    HeaderStyle-Width ="30%" ItemStyle-HorizontalAlign ="Left" >
<HeaderStyle HorizontalAlign="Center" Width="30%"></HeaderStyle>

<ItemStyle HorizontalAlign="Left"></ItemStyle>
                </asp:BoundField>
                    <asp:BoundField DataField="phno" HeaderText="Phone"
                    SortExpression="phno" HeaderStyle-HorizontalAlign ="Center"
                    HeaderStyle-Width ="25%" ItemStyle-HorizontalAlign ="Left" >
<HeaderStyle HorizontalAlign="Center" Width="25%"></HeaderStyle>

<ItemStyle HorizontalAlign="Left"></ItemStyle>
                </asp:BoundField>
                <asp:ButtonField CommandName = "btn_view" Text="Edit" HeaderStyle-HorizontalAlign = "Center"
                                 ItemStyle-HorizontalAlign = "Center"
                    HeaderStyle-Width = "10%" >
               
<HeaderStyle HorizontalAlign="Center" Width="10%"></HeaderStyle>

<ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:ButtonField>
               
            </Columns>
            <FooterStyle BackColor="Tan" />
            <PagerStyle BackColor="PaleGoldenrod" ForeColor="DarkSlateBlue"
                HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />
            <HeaderStyle BackColor="Tan" Font-Bold="True" />
            <AlternatingRowStyle BackColor="PaleGoldenrod" />
        </asp:GridView>
        </div>  

    </form>
</body>
</html>
