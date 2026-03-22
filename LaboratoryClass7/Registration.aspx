<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Registration.aspx.cs" Inherits="LaboratoryClass7.Registration" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Реєстрація</title>
</head>
<body>
    <form id="form2" runat="server">
        <div>
            <h3>Анкетні дані</h3>
            Ваше ПІБ:<br />
            <asp:TextBox ID="TextBoxFullName" runat="server"></asp:TextBox><br />
            Вік:<br />
            <asp:TextBox ID="TextBoxAge" runat="server"></asp:TextBox><br />
            
            <h3>Авторизація</h3>
            Логін:<br />
            <asp:TextBox ID="TextBoxLogin" runat="server"></asp:TextBox><br />
            Пароль:<br />
            <asp:TextBox ID="TextBoxPass" TextMode="Password" runat="server"></asp:TextBox><br /><br />
            
            <asp:Button ID="ButtonRegister" runat="server" OnClick="ButtonRegister_Click" Text="Зареєструватись" /><br /><br />
            <asp:Label ID="LabelStatus" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>