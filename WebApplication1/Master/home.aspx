<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="home.aspx.cs" Inherits="WebApplication1.home" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>home_page
    </title>
    <%--<script runat="server">

    protected void img_home_Click(object sender, ImageClickEventArgs e)
    {

    }

    protected void Menu1_MenuItemClick(object sender, MenuEventArgs e)
    {

    }
</script>--%>

    <style type="text/css">
        .staticMenuItem {
            font-size: 20px;
        }

        .dynamicMenuItem {
            font-size: 20px;
        }

        .auto-style2 {
            font-style: oblique;
            color: red;
            font-size: 2.5em;
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1 class="auto-style2">STORE</h1>

            <asp:Panel ID="panl1" runat="server" BackColor="green" Style="width: 100%; font-family: Arial; height: 25px; padding: 10px;">

                <asp:ImageButton ID="image_home"
                    runat="server"
                    ImageUrl="~/image\homeimage.jfif"
                    OnClick="image_home_Click" AccessKey="h"
                    Style="left: 86%; position: absolute; top: 105px; height: 24px; right: 152px;"
                    PostBackUrl="~/masterdefaultpage.aspx"
                    ToolTip="Home Alt+H" BorderColor='Silver'
                    BorderWidth="5px" Visible="false" />

                <asp:Menu ID="menu1" runat="server" Orientation="Horizontal"
                    BackColor="YellowGreen" Font-Size="large"
                    DynamicMenuItemStyle-BackColor="red"
                    DynamicHoverStyle-BackColor="ControlText" OnMenuItemClick="menu1_MenuItemClick"
                    ForeColor="white">

                    <StaticMenuItemStyle HorizontalPadding="30px" />
                    <DynamicHoverStyle BackColor="ControlText" />
                    <DynamicMenuItemStyle BackColor="blue" />
                    <StaticHoverStyle BackColor="pink" ForeColor="black" />

                    <Items>
                        <asp:MenuItem Text="Master">
                            <asp:MenuItem Text="State" NavigateUrl="~/Master/state.aspx"></asp:MenuItem>

                            <asp:MenuItem Text="UOM" NavigateUrl="~/Master/UOM.aspx"></asp:MenuItem>

                            <asp:MenuItem Text="Product" NavigateUrl="~/Master/Product.aspx"></asp:MenuItem>

                            <asp:MenuItem Text="Customer" NavigateUrl="~/Master/customer.aspx"></asp:MenuItem>

                            <asp:MenuItem Text="Supplier" NavigateUrl="~/Master/supplier.aspx"></asp:MenuItem>
                        </asp:MenuItem>


                        <asp:MenuItem Text="Transaction">
                            <asp:MenuItem Text="Purchase Bill" NavigateUrl="~/Transaction/Purchasebill.aspx"></asp:MenuItem>
                            <asp:MenuItem Text="Sales Bill" NavigateUrl="~/transaction/Sales Bill.aspx"></asp:MenuItem>
                        </asp:MenuItem>

                        <asp:MenuItem Text="Reports">
                            <asp:MenuItem Text="Sales Bill" NavigateUrl="~/salesreport.aspx"></asp:MenuItem>
                            <asp:MenuItem Text="Purchase Reports" NavigateUrl="~/purchasereport.aspx"></asp:MenuItem>
                           <%-- <asp:MenuItem Text="Reports" NavigateUrl="~/Reports.aspx"></asp:MenuItem>
                            <asp:MenuItem Text="Chart" NavigateUrl="~/chart.aspx"></asp:MenuItem>--%>
                        </asp:MenuItem>

                    </Items>
                </asp:Menu>
            </asp:Panel>
        </div>

    </form>
</body>
</html>
