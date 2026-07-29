<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewUserLog.aspx.cs" Inherits="UJ.Admin.ViewUserLog" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>


    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="GridViewUseLog" runat="server" AutoGenerateColumns="true">
                <EmptyDataTemplate>
                    <div>
                        No record found
                    </div>
                </EmptyDataTemplate>
              <Columns>
                    <%--  <asp:BoundField HeaderText="Name" SortExpression="Name"
                        DataField="Name" HeaderStyle-HorizontalAlign="Left" ReadOnly="True" />
                    <asp:BoundField HeaderText="Surname" SortExpression="Surname"
                        DataField="Surname" HeaderStyle-HorizontalAlign="Left" ReadOnly="True" />

                    <asp:BoundField HeaderText="Username" SortExpression="Username"
                        DataField="Username" HeaderStyle-HorizontalAlign="Left" ReadOnly="True" />

                    <asp:BoundField HeaderText="DateCreated" SortExpression="DateCreated"
                        DataField="DateCreated" HeaderStyle-HorizontalAlign="Left" ReadOnly="True" />

                    <asp:BoundField HeaderText="DateUpdated" SortExpression="DateUpdated"
                        DataField="DateUpdated" HeaderStyle-HorizontalAlign="Left" ReadOnly="True" />
                        
                    <asp:BoundField HeaderText="Status" SortExpression="Status"
                        DataField="Status" HeaderStyle-HorizontalAlign="Left" ReadOnly="True" />--%>
                    <asp:TemplateField HeaderText="">
                        <ItemTemplate>
                            <asp:LinkButton ID="ID" runat="server" OnClick="GetSelectedRow"
                                Text='View Log'></asp:LinkButton>
                            <asp:HiddenField ID="hfFeedID" Value='<%# Eval("ID") %>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
        <br />
        <br />
        Log Details
          <br />
        <br />
        <div>
            <asp:GridView ID="GridViewLogDetails" runat="server" AutoGenerateColumns="true">
                <EmptyDataTemplate>
                    <div>
                        No record found
                    </div>
                </EmptyDataTemplate>
              <%--  <Columns>
                    <asp:BoundField HeaderText="Name" SortExpression="Name"
                        DataField="Name" HeaderStyle-HorizontalAlign="Left" ReadOnly="True" />
                    <asp:BoundField HeaderText="Surname" SortExpression="Surname"
                        DataField="Surname" HeaderStyle-HorizontalAlign="Left" ReadOnly="True" />
                    <asp:BoundField HeaderText="DateCreated" SortExpression="DateCreated"
                        DataField="DateCreated" HeaderStyle-HorizontalAlign="Left" ReadOnly="True" />

                    <asp:BoundField HeaderText="DateUpdated" SortExpression="DateUpdated"
                        DataField="DateUpdated" HeaderStyle-HorizontalAlign="Left" ReadOnly="True" />
                </Columns>--%>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
