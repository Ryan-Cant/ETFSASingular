<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MaintenanceDocuments.aspx.vb" Inherits="CSWeb.MaintenanceDocuments" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <% Using h = Helpers
      With h.Toolbar
        .Helpers.HTML.Heading2("Maintenance Documents")
        
        With .Helpers.Button(Singular.Web.DefinedButtonType.Save)
          .AddBinding(Singular.Web.KnockoutBindingString.enable, "$root.IsDirty")
          .AddBinding(Singular.Web.KnockoutBindingString.click, "SaveList($data)")
        End With
        
        With .Helpers.Button(Singular.Web.DefinedButtonType.Undo)
          .AddBinding(Singular.Web.KnockoutBindingString.click, "UnDoList($data)")
          .AddBinding(Singular.Web.KnockoutBindingString.enable, "$root.IsDirty")
        End With
      End With
      
      h.MessageHolder()
      
      With h.Div
        
        With .Helpers.TableFor(Of CSLib.Maintenance.MaintenanceDocument)(Function(c) c.MaintenanceDocumentList, True, True)
          .Style.Width = "800px"
         
          With .FirstRow.AddColumn("Document")
            .Helpers.DocumentManager().AllowOverwrite = True
       
        End With
        With .FirstRow.AddColumn(Function(c) c.MaintenanceDocTypeID)
            
        End With
      End With
      End With
      
      With h.HTMLTag("p")
        .Style.Height = "20px"
      End With
      
    End Using
    
    %>

  <script type="text/javascript">

    function SaveList(obj) {

      ViewModel.CallServerMethod('SaveMaintenanceDocumentList', { mMaintenanceDocumentList: ViewModel.MaintenanceDocumentList.Serialise() }, function (result) {
          if (result.Success) {
            ViewModel.MaintenanceDocumentList.Set(result.Data);
            Singular.AddMessage(3, 'Save', 'Saved Successfully.').Fade(2000);
            UnDoList(obj,1)
          } else {
            alert(result.ErrorText);
          }
    });
    }

    function UnDoList(obj, reloadMsg) {

      ViewModel.CallServerMethod('UnDoMaintenanceDocumentList', {}, function (result) {
        if (result.Success) {
          ViewModel.MaintenanceDocumentList.Set(result.Data);
          if (reloadMsg == 1) {

          } else {
              Singular.AddMessage(4, 'UnDo', 'UnDo Completed Successfully.').Fade(2000);

          }


          
        } else {
          alert(result.ErrorText);
        }
      });
    }

    function reloadPage() {
      window.location.reload()
    }

    
  </script>

</asp:Content>
