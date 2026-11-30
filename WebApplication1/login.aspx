<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login Form</title>
             <style type ="text/css">
        body
        {
            text-align: center;
            margin-top: 10rem;
            font-size: 2rem;
            font-size: large;
            padding-bottom:10px;
        }       
        form
        {
            border: solid;
            margin-left: 30%;
            margin-right: 30%;
            padding-bottom: 15px;
        }
        div
        {
            padding: 10px;
        }
        .btn-login
        {
            margin-left: 10%;
        }
        .checkbox
        {
            margin-left: 15%;
        }
        </style>
    <script type="text/javascript">
        function togglePasswordVisibility()
        {
            var passwordField = document.getElementById('<%= Text_password.ClientID %>');
            var checkbox = document.getElementById('showPasswordCheckbox');
            if (checkbox.checked) 
            {
                passwordField.type = 'text';
            } else 
                  {
                    passwordField.type = 'password';
                  }
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <center>
        <div>
            <asp:Label ID="Label1" runat="server" Text="Login" ForeColor="#FF0066" style="font-weight: 700; font-size: xx-large"></asp:Label>
        </div>
        <div>
            <asp:Label ID="Label2" runat="server" Text="Username" style="font-weight: 700"></asp:Label>
            <asp:TextBox ID="Text_username" runat="server" Width="150px"></asp:TextBox>
        </div>
        <div>
            <asp:Label ID="Label3" runat="server" Text="Password" style="font-weight: 700"></asp:Label>
            <asp:TextBox ID="Text_password" runat="server" TextMode="Password" Width="150px"></asp:TextBox>
        </div>
        <input id="showPasswordCheckbox" class="checkbox" type="checkbox" onchange="togglePasswordVisibility()" /> Show password
      <div>
            <asp:Button CssClass="btn-login" ID="Button" runat="server" Text="Login" BackColor="#009933" OnClick ="Button_Click" ForeColor="White" style="font-weight: 700" Height="30px" Width="80px"></asp:Button>
        </div>   
            </center>        
   </div>
    </form>
</body>
</html>
