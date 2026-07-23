<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="dropdown.aspx.cs" Inherits="_0723exam.exam1.dropdown" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
          <div>
            <asp:DropDownList ID="DropDownList1" runat="server">
                <asp:ListItem Value="green"></asp:ListItem>
                <asp:ListItem Value="red"></asp:ListItem>
            </asp:DropDownList><asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" />
        </div>
</asp:Content>