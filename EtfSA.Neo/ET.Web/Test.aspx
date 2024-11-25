<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Test.aspx.vb" Inherits="ET.Web.Test" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <% Using h = Helpers

      h.HTML.Heading2("test")

      With h.Button("Test TAU Sync Schedule Program", Singular.Web.ButtonMainStyle.Primary, Singular.Web.ButtonSize.Normal, Singular.Web.FontAwesomeIcon.blank)
        .AddBinding(Singular.Web.KnockoutBindingString.click, "TestTAUSyncSchedule()")
      End With

      With h.Button("Test Global Schedule Program", Singular.Web.ButtonMainStyle.Primary, Singular.Web.ButtonSize.Normal, Singular.Web.FontAwesomeIcon.blank)
        .AddBinding(Singular.Web.KnockoutBindingString.click, "testGlobalSchedule()")
      End With

      With h.Button("Test Trade Request Schedule Program", Singular.Web.ButtonMainStyle.Primary, Singular.Web.ButtonSize.Normal, Singular.Web.FontAwesomeIcon.blank)
        .AddBinding(Singular.Web.KnockoutBindingString.click, "testTradeRequestSchedule()")
      End With

      With h.Button("Test Hyphen Schedule Program", Singular.Web.ButtonMainStyle.Primary, Singular.Web.ButtonSize.Normal, Singular.Web.FontAwesomeIcon.blank)
        .AddBinding(Singular.Web.KnockoutBindingString.click, "testHyphenSchedule()")
      End With

      With h.Button("Test Email Schedule Program", Singular.Web.ButtonMainStyle.Primary, Singular.Web.ButtonSize.Normal, Singular.Web.FontAwesomeIcon.blank)
        .AddBinding(Singular.Web.KnockoutBindingString.click, "testEmailSchedule()")
      End With

      With h.Button("Test SMS Schedule Program", Singular.Web.ButtonMainStyle.Primary, Singular.Web.ButtonSize.Normal, Singular.Web.FontAwesomeIcon.blank)
        .AddBinding(Singular.Web.KnockoutBindingString.click, "testSMSSchedule()")
      End With

    End Using
  %>

  <script type="text/javascript">

    function TestTAUSyncSchedule() {
      ViewModel.CallServerMethod('TestTAUSyncSchedule', {}, function (result) {
        Singular.ShowMessage('Execute', 'Complete');
      });
    }

    function testGlobalSchedule() {
      ViewModel.CallServerMethod('TestGlobalSchedule', {}, function (result) {
        Singular.ShowMessage('Execute', 'Complete');
      });
    }

    function testTradeRequestSchedule() {
      ViewModel.CallServerMethod('TestTradeRequestSchedule', {}, function (result) {
        Singular.ShowMessage('Execute', 'Complete');
      });
    }

    function testHyphenSchedule() {
      ViewModel.CallServerMethod('TestHyphenSchedule', {}, function (result) {
        Singular.ShowMessage('Execute', 'Complete');
      });
    }

    function testEmailSchedule() {
      ViewModel.CallServerMethod('TestEmailSchedule', {}, function (result) {
        Singular.ShowMessage('Execute', 'Complete');
      });
    }

    function testSMSSchedule() {
      ViewModel.CallServerMethod('TestSMSSchedule', {}, function (result) {
        Singular.ShowMessage('Execute', 'Complete');
      });
    }

  </script>


</asp:Content>
