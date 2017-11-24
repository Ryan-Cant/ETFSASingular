Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports Csla

Public Class CheckQueries
  Inherits CSPageBase(Of CheckQueriesVM)

End Class


Public Class CheckQueriesVM
  Inherits CSViewModel(Of CheckQueriesVM)

  Public Shared CheckQueryListProperty As PropertyInfo(Of Singular.CheckQueries.CheckQueryList) = RegisterProperty(Of Singular.CheckQueries.CheckQueryList)(Function(c) c.CheckQueryList)

  Public Property CheckQueryList() As Singular.CheckQueries.CheckQueryList
    Get
      Return GetProperty(CheckQueryListProperty)
    End Get
    Set(value As Singular.CheckQueries.CheckQueryList)
      SetProperty(CheckQueryListProperty, value)
    End Set
  End Property

  Public Property DownloadAll As Boolean = False


  Protected Overrides Sub Setup()
    MyBase.Setup()

    CheckQueryList = Singular.CheckQueries.CheckQueryList.GetCheckQueriesList()

  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command
      '    Case "RunAll"
      '      For Each cq In CheckQueryList
      '        If cq.Status = 1 Then
      '          cq.Run()
      '        End If
      '      Next

      '    Case "Run"
      '      Dim cq = Singular.CheckQueries.CheckQueryList.GetCheckQueriesList().Where(Function(c) c.Description = CommandArgs.ClientArgs).FirstOrDefault()
      '      If cq.Status = 1 Then
      '        cq.Run()
      '      End If

      Case "Download"
        Dim cq = CheckQueryList.Where(Function(c) c.Description = CommandArgs.ClientArgs).FirstOrDefault()
        cq.Run()
        Dim ee As Singular.Data.ExcelExporter = New Singular.Data.ExcelExporter
        ee.PopulateData(cq.CheckQueryDataSet)
        SendFile(cq.Name & ".xls", ee.GetStream.ToArray())
    End Select

  End Sub

#Region "Call Server Methods"

  <Singular.Web.WebCallable>
  Public Shared Function Run(ByVal Description As String) As Integer

    Dim CheckQueryList As Singular.CheckQueries.CheckQueryList = Singular.CheckQueries.CheckQueryList.GetCheckQueriesList()

    Dim CheckQuery As Singular.CheckQueries.CheckQuery = CheckQueryList.Where(Function(c) c.Description = Description).FirstOrDefault()

    If CheckQuery.Status = Singular.CheckQueries.CheckQueryStatus.Pending Then
      CheckQuery.Run()
    End If

    Return CheckQuery.Status



  End Function

  <Singular.Web.WebCallable>
  Public Shared Function RunAll() As Singular.CheckQueries.CheckQueryList

    Dim CheckQueryList As Singular.CheckQueries.CheckQueryList = Singular.CheckQueries.CheckQueryList.GetCheckQueriesList()

    For Each cq As Singular.CheckQueries.CheckQuery In CheckQueryList
      If cq.Status = Singular.CheckQueries.CheckQueryStatus.Pending Then
        cq.Run()
      End If

    Next


    Return CheckQueryList

   
  End Function

#End Region



End Class