<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Test.aspx.vb" Inherits="CSWeb.Test" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <% Using h = Helpers

      h.HTML.Heading2("test")

      With h.Button("Test Price Import", Singular.Web.ButtonMainStyle.Primary, Singular.Web.ButtonSize.Normal, Singular.Web.FontAwesomeIcon.blank)
        .AddBinding(Singular.Web.KnockoutBindingString.click, "TestPriceImport()")
      End With

    End Using
    %>
  
  <script type="text/javascript">

    function TestPriceImport() {
      ViewModel.CallServerMethod('TestPriceImport', {}, function (result) {
        Singular.ShowMessage('Execute', 'Complete');
      });
    }
        
  </script>


</asp:Content>
