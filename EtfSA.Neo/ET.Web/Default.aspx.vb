Imports ET.Lib.Investors

Public Class _Default
  Inherits ETPageBase(Of DefaultVM)

  Public Sub New()

    'Dim x = ET.Lib.CommonData.Lists.ThisIsMe
    'x.IDCheck()
    'x.GetAvailableModulesMethod()

    'Debug.Print(x.Verify("8303195068085", "acronwright@singular.co.za"))
    'x.TestInvite()

    'If x.Authenticate Then
    'ET.Lib.test.test(x.access_token)
    'End If

  End Sub

End Class

Public Class DefaultVM
  Inherits ETViewModel(Of DefaultVM)
  Public Property HasStatisticAccess As Boolean
  Public Property GridList As New List(Of ReportDetail)


  Protected Overrides Sub Setup()
    GenearteInvestorStatic(GridList)
    MyBase.Setup()
    HasStatisticAccess = Singular.Security.HasAccess("Reports.Statistics Dashboard")
  End Sub

  Public Sub GenearteInvestorStatic(ByRef testList As List(Of ReportDetail))

    Dim DataSet = Singular.CommandProc.GetDataSet("GetProcs.getInvestorStatistics", {}, {})
    For Each DataRow In DataSet.Tables(0).Rows
      testList.Add(New ReportDetail With {
        .Description = DataRow("Description"),
        .ValuePeriod = DataRow("ValuePeriod"),
        .Value = DataRow("Value")
         })

    Next
  End Sub

End Class

Public Class ReportDetail

  Public Property Description As String
  Public Property Value As String
  Public Property ValuePeriod As String

End Class


