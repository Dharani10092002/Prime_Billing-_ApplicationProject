                  <%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Sales Bill.aspx.cs" Inherits="SalesBill" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>salesbill_page</title>
    <script type="text/javascript">
        function isNumberKey(sender, evt) {
            var txt = sender.value;
            var dotcontainer = txt.split('.');
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (!(dotcontainer.length == 1 && charCode == 46) && charCode > 31 && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }

        function mathRoundForTaxes(source) {
            var txtBox = document.getElementById(source);
            var txt = txtBox.value;
            if (!isNaN(txt) && isFinite(txt) && txt.length != 0) {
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
    <style type="text/css">
        div.main {
            background-color: blue;
            margin-left: 0%;
            width: 100%;
            height: 40px;
        }

        h3 {
            text-align: center;
            color: White;
            text-decoration: underline;
        }

        div.sub {
            background-color: #5F9EA0;
            margin-left: 0%;
            width: 100%;
            height: 40px;
        }

        .TextBoxReadOnly {
            /*#D1DFF0*/
            background-color: #EAE8E8;
            font-size: 10pt;
            border: solid 1px gray;
            font-family: 'Arial';
        }

        .InputRow {
            /*#bcbdbd  #ECE5E5 #EAE8E8*/
            background-color: #F4F1F1; /*#F2F6FB; /*#EAEFF9;#E3E9F3;*/
            line-height: 20pt;
            font-family: Arial;
        }

        .SmallerButtonClass {
            border: 1px outset #67696c;
            background-color: #D3D3D3;
            color: black;
            width: 75px;
            cursor: pointer;
        }

        div.ssub {
            background-color: #5F9EA0;
            margin-left: 0%;
            width: 128%;
            height: 40px;
        }

        .style8 {
            width: 258px;
        }

        .required {
            color: black;
            font-size: 12px;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div class="sub" style="text-align: center; width: 100%;">
            <h3>Bill</h3>
        </div>

        <div>
            <table style="width: 100%;">
                <tr class="InputRow">
                    <td style="text-align: left">
                        <asp:Label ID="lbl_billno" runat="server" Text=" Bill No"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txt_BillNo" runat="server" ReadOnly="false"
                            OnKeyPress="return isNumberKey(this, event);" MaxLength="8" TabIndex="1"
                            Width="85px" Style="text-align: center" Height="25px"></asp:TextBox>
                    </td>

                    <td style="text-align: left">
                        <asp:Label ID="lbl_billdate" runat="server" Text="Bill Date"></asp:Label>
                    </td>
                    <td style="text-align: left" class="style8">
                        <asp:TextBox ID="txt_BillDate" runat="server" TabIndex="2" Style="text-align: center"
                            ReadOnly="true" CssClass="TextBoxReadOnly" Width="181px" Enabled="False"
                            Height="25px" OnTextChanged="txt_BillDate_TextChanged" AutoPostBack="true"></asp:TextBox>
                    </td>
                </tr>

                <tr class="InputRow">
                    <td style="text-align: left" class="style10">
                        <asp:Label ID="lbl_cuscode" runat="server" Text="Customer Code"></asp:Label>
                    </td>

                    <td>
                        <asp:DropDownList ID="ddl_cuscode" runat="server" TabIndex="7"
                            Style="width: 150px" OnSelectedIndexChanged="ddl_cuscode_OnSelectedIndexChanged" AutoPostBack="true" Width="149px">
                        </asp:DropDownList>
                       <asp:TextBox ID="txt_cusname" runat="server" ReadOnly="true" CssClass="TextBoxReadOnly"
                            Text="" Width="190px" Height="25px" Visible="true"></asp:TextBox>
                    </td>
                    <td>
                        <asp:Label ID="lbl_billamount" runat="server" Text="Bill Amount"> </asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txt_BillAmount" TabIndex="5" ReadOnly="true" CssClass="TextBoxReadOnly"
                            Style="text-align: right" runat="server" Text="" Height="25px" Width="150px"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

        <asp:Panel ID="pan_grid" runat="server" Width="100%" ScrollBars="Horizontal">
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    <asp:GridView ID="gv_bill_dtls" runat="server" AutoGenerateColumns="False" CellPadding="4"
        ForeColor="#333333" ShowFooter="True" Width="100%" GridLines="None">
        <Columns>
            <asp:BoundField DataField="slno" HeaderText="SlNo" />
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:CheckBox ID="chkdelete" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Product Code *">
                <ItemTemplate>
                    <asp:TextBox ID="txt_prodcode" runat="server" AutoPostBack="true"
                        MaxLength="6" Style="text-align: center" TabIndex="8"
                        OnTextChanged="txt_prodcode_TextChanged" Width="150px"></asp:TextBox>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Button ID="btn_add" runat="server" CssClass="SmallerButtonClass"
                        OnClick="ButtonAdd_Click" TabIndex="24" Text="AddNewRow" Width="100" />
                </FooterTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Description">
                <ItemTemplate>
                    <asp:TextBox ID="txt_proddesc" runat="server" CssClass="TextBoxReadOnly"
                        ReadOnly="true" Style="text-align: left" TabIndex="9"
                        Width="250px"></asp:TextBox>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Button ID="Button_delete" runat="server" CssClass="SmallerButtonClass"
                        OnClick="Button_delete_click" TabIndex="25" Text="Delete" Width="100" />
                </FooterTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="UOM">
                <ItemTemplate>
                    <asp:TextBox ID="txt_uomdesc" runat="server" CssClass="TextBoxReadOnly"
                        MaxLength="6" ReadOnly="true" Style="text-align: left" TabIndex="10"
                        Width="100px"></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Stock" Visible="false">
                <ItemTemplate>
                    <asp:TextBox ID="txt_stock" runat="server" AutoPostBack="true" MaxLength="13"
                        onchange="mathRoundForTaxes(this.id);"
                        OnKeyPress="return isNumberKey(this, event);"
                        Style="text-align: right" TabIndex="12"
                        Width="100px" Visibl="false"></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Qty">
                <ItemTemplate>
                    <asp:TextBox ID="txt_BillQty" runat="server" AutoPostBack="true" MaxLength="13"
                        onchange="mathRoundForTaxes(this.id);" OnTextChanged="txt_BillQty_TextChanged"
                        OnKeyPress="return isNumberKey(this, event);"
                        Style="text-align: right" TabIndex="12"
                        Width="100px"></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Rate ">
                <ItemTemplate>
                    <asp:TextBox ID="txt_billrate" runat="server" CssClass="TextBoxReadOnly"
                        MaxLength="12" onchange="mathRoundForTaxes(this.id);"
                        OnKeyPress="return isNumberKey(this, event);" ReadOnly="true"
                        Style="text-align: right" TabIndex="13" Width="100px"></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Amount">
                <ItemTemplate>
                    <asp:TextBox ID="txt_Amount" runat="server" CssClass="TextBoxReadOnly"
                        MaxLength="6" ReadOnly="true" Style="text-align: right" TabIndex="18"
                        Width="100px"></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EditRowStyle BackColor="#2461BF" />
        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#2461BF" ForeColor="White"
            HorizontalAlign="Center" />
        <RowStyle BackColor="#EFF3FB" />
        <SelectedRowStyle BackColor="#D1DDF1" ForeColor="#333333" Font-Bold="True" />
        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
        <AlternatingRowStyle BackColor="White" />
        <SortedAscendingCellStyle BackColor="#F5F7FB" />
        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
        <SortedDescendingCellStyle BackColor="#E9EBEF" />
        <SortedDescendingHeaderStyle BackColor="#4870BE" />
    </asp:GridView>
        </asp:Panel>

        <div class="ssub" style="width: 100%;">
            <table align="center">
                <tr style="width: 128px">
                    <td colspan="2" style="text-align: center; vertical-align: middle;">
                        <asp:Button ID="btn_insert" runat="server" Text="Save" TabIndex="19"
                            CssClass="SmallerButtonClass" OnClick="btn_insert_Click" />
                        &nbsp; 
                        <asp:Button ID="btn_delete" runat="server" Text="Delete" TabIndex="20"
                            CssClass="SmallerButtonClass" OnClick="btn_delete_Click" />
                        &nbsp
                       <asp:Button ID="btn_update" TabIndex="21"
                           runat="server" Text="Update"
                           CssClass="SmallerButtonClass" OnClick="btn_update_Click" />
                        &nbsp
                       <asp:Button ID="btn_view" TabIndex="22"
                           runat="server" Text="Edit"
                           CssClass="SmallerButtonClass" OnClick="btn_view_Click" />
                        &nbsp
                    <asp:Button ID="btn_clear" TabIndex="23"
                        runat="server" Text="Clear" CssClass="SmallerButtonClass" OnClick="btn_clear_Click" />
                    </td>
                </tr>
            </table>
        </div>


    </form>
</body>
</html>

 
