<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Maintenance.aspx.vb" Inherits="ET.Web.Maintenance" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

<style type="text/css">

.MainSection
{
  float: left;
  width: 250px;
  background-color: #f5f5f5;
  border-radius: 3px;
  margin: 5px;
}
.MainSection .Heading
{
  background-color: #00b3c3;
  border-radius: 3px 3px 0 0;
  padding: 5px;
  font-size:16px;
  font-variant:small-caps;
  color: #fff;
}
.MainSection a
{
  text-decoration:none; 
  font-size: 9.5pt;
  color: #4B6375;
}
.MainSection a:hover
{
  color: #00b3c3;
}
.MainSection li
{
  font-size:11pt;
}

</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<% Using h = Helpers

    h.Control(New Singular.Web.MaintenanceHelpers.MaintenanceStateControl)

  End Using%>

<script type="text/javascript">

  function SoftDeleteInstrument(instrument) {
    Singular.ShowMessageQuestion('Warning', 'Are you sure you want to delete this instrument?', function () {
      ViewModel.CallServerMethod("SoftDeleteInstrument", { InstrumentID: instrument.InstrumentID() }, function (result) {
        Singular.ShowLoadingBar();
        if (result.Success) {
          location.reload();
        } else {
          Singular.ShowMessage("Failed to delete instrument.", result.ErrorText);
        }
        Singular.HideLoadingBar();
      });
    });
  }

</script>

</asp:Content>
