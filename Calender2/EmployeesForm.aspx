<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EmployeesForm.aspx.cs" Inherits="Calender2.EmployeesForm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="mng" runat="server"></asp:ScriptManager>
        <div>
            <center>
                <table style="height: 500px;background-color:aqua">
                    <tr>
                        <td>Employee Name:</td>
                        <td>
                            <asp:TextBox ID="txtname" runat="server"></asp:TextBox></td>
                    </tr>

                    <tr>
                        <td>Employee City:</td>
                        <td>
                            <asp:TextBox ID="txtcity" runat="server"></asp:TextBox></td>
                    </tr>

                    <tr>
                        <td>Employee Gender:</td>
                        <td>
                            <asp:TextBox ID="txtgender" runat="server"></asp:TextBox></td>
                    </tr>

                    <tr>
                        <td>Employee Course:</td>
                        <td>
                            <asp:TextBox ID="txtcourse" runat="server"></asp:TextBox></td>
                    </tr>

                    <tr>
                        <td>Date Of Birth:</td>
                        <td>
                            <asp:TextBox ID="txtdob" runat="server"></asp:TextBox>
                            <ajax:CalendarExtender ID="caldob" runat="server" PopupButtonID="txtdob" PopupPosition="TopRight" TargetControlID="txtdob" />
                        </td>

                    </tr>

                    <tr>
                        <td></td>
                        <td>
                            <asp:Button ID="btnsave" runat="server" Text="Save" OnClick="btnsave_Click" /></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:GridView ID="gvemployee" runat="server" AutoGenerateColumns="false" OnRowCommand="gvemployee_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Employee Id">
                                        <ItemTemplate>
                                            <%#Eval("empid") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Employee Name">
                                        <ItemTemplate>
                                            <%#Eval("empname") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Employee City">
                                        <ItemTemplate>
                                            <%#Eval("empcity") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Employee Gender">
                                        <ItemTemplate>
                                            <%#Eval("empgender") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Employee Course">
                                        <ItemTemplate>
                                            <%#Eval("empcourse") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Date Of Birth">
                                        <ItemTemplate>
                                            <%#Eval("date_of_birth") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btndelete" runat="server" Text="Delete" CommandName="A" CommandArgument='<%#Eval("empid") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnedit" runat="server" Text="Edit" CommandName="B" CommandArgument='<%#Eval("empid") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>

                </table>
            </center>
        </div>
    </form>
</body>
</html>
