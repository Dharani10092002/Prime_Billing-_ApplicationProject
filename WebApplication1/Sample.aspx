<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Sample.aspx.cs" Inherits="Sample" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
             <asp:Panel ID="panel1" runat ="server" BorderWidth ="2px" BorderStyle="Solid" style="left:45px; 
        position:absolute; top:140px; height:270px;" Width ="700px">

        <asp:Label ID="lbl_PurNo" runat ="server" Text ="Purchase No" style ="left:160px; position:absolute; 
            font-family:Verdana; top:80px;" Width ="100px"></asp:Label>
                
        <asp:DropDownList ID ="ddl_PurNo" runat ="server" Height ="25px" Width ="230px" 
            style ="left:270px; position:absolute;top:80px; bottom:100px;"></asp:DropDownList>

        <asp:Button ID = "btnclear" runat ="server" BackColor="Silver" Height ="30px" AccessKey ="C" ToolTip ="Alt+C" 
                    OnClick ="btnclear_Click" style ="left:350px; position:absolute; font-family:Verdana; top:170px; width:60px;"
                    Text ="Clear" />

        <asp:Button ID = "btnview" runat ="server" BackColor="Silver" Height ="30px" margin-right ="0px" AccessKey ="V" ToolTip ="Alt+V" 
                    OnClick ="btnview_Click" style ="left:260px; position:absolute; font-family:Verdana; top:170px; width:60px;"
                    Text ="View" />
                
    </asp:Panel>          
        </div>
    </form>
</body>
</html>
