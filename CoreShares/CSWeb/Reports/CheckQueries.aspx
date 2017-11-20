<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="CheckQueries.aspx.vb" Inherits="CSWeb.CheckQueries" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <%
    
    Using h = Helpers
      With Helpers.Div
   
        .AddClass("whiteborder")
        With .Helpers.Div
   
          .Helpers.HTML("<h3>Check Queries</h3>")
          .AddClass("whiteborderbottom")
          .Style.PaddingAll("15px")
          With .Helpers.Button("RunAll", "Run All")
            .AddBinding(Singular.Web.KnockoutBindingString.click, "RunAll()")
            .PostBackType = Singular.Web.PostBackType.Ajax
            
          End With
          
          .Helpers.MessageHolder()
   
        End With
        With .Helpers.Div
          .Style.PaddingAll("20px")
          With .Helpers.Div
            With .Helpers.TableFor(Of Singular.CheckQueries.CheckQuery)(Function(c) c.CheckQueryList, False, False)
   
              .FirstRow.AddReadOnlyColumn(Function(c) c.Description)
          
              'Status Image.
              With .FirstRow.AddColumn("")
                With .Helpers.Image(SrcDefined:=Singular.Web.DefinedImageType.BlankPage)
                  .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Status = 1)
                End With
                With .Helpers.Image(SrcDefined:=Singular.Web.DefinedImageType.Yes_GreenTick)
                  .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Status = 2)
                End With
                With .Helpers.Image(SrcDefined:=Singular.Web.DefinedImageType.No_RedCross)
                  .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Status = 3)
                End With
              End With
          
              'Buttons
              With .FirstRow.AddColumn()
                With .Helpers.Button("Run", "Run")
                  .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Status = 1)
                  .AddBinding(Singular.Web.KnockoutBindingString.click, "RunCheckQuery($data)")
                  .AddBinding(Singular.Web.KnockoutBindingString.ButtonArgument, Function(c) c.Description)
                  .PostBackType = Singular.Web.PostBackType.None
                End With
                With .Helpers.Button("Download", "View Results")
                  .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Status = 3)
                  .Image.SrcDefined = Singular.Web.DefinedImageType.Print
                  .PostBackType = Singular.Web.PostBackType.Full
                  .AddBinding(Singular.Web.KnockoutBindingString.ButtonArgument, Function(c) c.Description)
                End With
              End With
            End With
          End With
        End With
      End With
      

      
      
          
  
            
    End Using
    
  %>
  <script type="text/javascript">


    function RunCheckQuery(obj) {

      if (obj.Status() == 1) {

        ViewModel.CallServerMethod('Run', { Description: obj.Description(), ShowLoadingBar: true }, function (status) {
        

          obj.Status(status);
            Singular.AddMessage(3, 'Check Query', 'Check queries ran successfully').Fade(10000);

      
        },true);

      }
      else {
        ViewModel.CurrentCheckQuery(obj);
      }
    }


    function RunAll() {

      ViewModel.CallServerMethod('RunAll', { ShowLoadingBar: true }, function (CheckQueryList) {


        ViewModel.CheckQueryList.Set(CheckQueryList);
        ViewModel.DownloadAll(true);

        Singular.AddMessage(3, 'Check Query', 'Check queries ran successfully').Fade(10000);

      }, true);

    }



    //function RunCheckQuery(obj) {

    //  if (obj.Status() == 1) {
    //    Singular.SendROCommand('Run', obj.Description())
    //  } else {
    //    ViewModel.CurrentCheckQuery(obj)
    //  };
    //}

  </script>

</asp:Content>
