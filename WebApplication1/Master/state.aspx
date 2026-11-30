<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="state.aspx.cs" Inherits="state" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>state_page
    </title>

    <style type="text/css">
        h3 {
            text-align: center;
            text-decoration: underline;
            font-size: 25px;
        }

        div.sub {
            background-color: darkseagreen;
          /*  margin-left: 30%;*/
            width: 100%;
            height: 50px;
        }

        .InputRow {
            line-height: 50pt;
            font-family: Verdana;
            background-color: #A9A9A9;
            /*width: 30%;*/
        }

        .SmallerButtonClass {
            border: 5px outset darkseagreen;
            background-color: #D3D3D3;
            color: Blue;
            width: 75PX;
            cursor: pointer;
            height: 30px;
           margin-left: 80px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div class="sub" style="text-align: center">
                <h1>STATE</h1>
            </div>

            <table style="width: 100%;text-align: left">

                <tr class="InputRow">
                    <td style="text-align: left">
                        <asp:Label ID="lbl_scode" runat="server" Text="State Code "></asp:Label>
                    </td>
                    <td style="text-align: left">
                        <asp:TextBox ID="txt_scode" runat="server" TabIndex="1"
                            MaxLength="8" Width="80px" Style="text-align: center"></asp:TextBox>
                        <span style="color: Red; font-size: 25px">*</span>
                    </td>

                </tr>
                <tr class="InputRow">
                    <td style="text-align: left">
                        <asp:Label ID="lbl_sdesc" runat="server" Text="State Description"></asp:Label>
                    </td>
                    <td style="text-align: left">
                        <asp:TextBox ID="txt_sdesc" runat="server" TabIndex="2"
                            MaxLength="30" Width="240px"></asp:TextBox>
                        <span style="color: Red; font-size: 25px">*</span>
                    </td>

                </tr>
            </table>
            <div>
                <table align="center">
                    <tr>
                        <td colspan="2" style="text-align: center; vertical-align: middle;">
                            <asp:Button ID="btn_insert" runat="server" Text="Save"
                                CssClass="SmallerButtonClass" TabIndex="3" OnClick="btn_insert_Click" />
                            &nbsp; 
                        <asp:Button ID="btn_clear" TabIndex="6"
                            runat="server" Text="Clear" CssClass="SmallerButtonClass"
                            OnClick="btn_clear_Click" />

                            &nbsp;
                       <asp:Button ID="btn_update" TabIndex="5"
                           runat="server" Text="Update" CssClass="SmallerButtonClass"
                           OnClick="btn_update_Click" />

                            &nbsp;
                        <asp:Button ID="btn_delete" TabIndex="4"
                            runat="server" Text="Delete" CssClass="SmallerButtonClass"
                            OnClick="btn_delete_Click" />
                        </td>
                    </tr>
                </table>
            </div>
            <div ><%--id="gridview" bordercolor="yellow" borderwidth="10px" style="height: 500px; overflow: auto;">--%>
                <asp:GridView ID="gv_state" runat="server" Font-Names="Arial" Font-Size="10pt"
                    AutoGenerateColumns="False" DataKeyNames="statecode, statedesc"
                    BackColor="gray" Width="100%" OnRowCommand="gv_state_RowCommand"
                    BorderColor="black" BorderWidth="5px" CellPadding="16" ForeColor="Black"
                    GridLines="Vertical"
                    OnSelectedIndexChanged="gv_state_SelectedIndexChanged">

                    <Columns>
                        <asp:BoundField HeaderText="State Code" DataField="statecode" ReadOnly="True"
                            SortExpression="statecode" HeaderStyle-HorizontalAlign="center" HeaderStyle-Width="10%"
                            ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="statedesc" HeaderText="Description"
                            SortExpression="State Description" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="25%"
                            ItemStyle-HorizontalAlign="center" />
                        <asp:ButtonField CommandName="btn_view" Text="Edit" 
                            ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="10%" />
                    </Columns>

           <%--         <FooterStyle BackColor="yellow" />--%>
                    <%--<PagerStyle BackColor="Brown" ForeColor="ButtonFace"
                        HorizontalAlign="Center" />--%>
                    <%--<SelectedRowStyle BackColor="red" ForeColor="GhostWhite" />--%>
                    <HeaderStyle BackColor="#d49185" Font-Bold="True" />
                    <AlternatingRowStyle BackColor="#e6dada" />

                </asp:GridView>
            </div>

        </div>
    </form>
</body>
</html>





