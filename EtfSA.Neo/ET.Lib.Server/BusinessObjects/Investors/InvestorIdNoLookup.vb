Namespace Investors

  Public Class InvestorIdNoLookup
    Public Property InvestorID As Integer
    Public Property IDNo As String

    Public Function GetInvestorList() As List(Of InvestorIdNoLookup)
      Dim ReturnList = New List(Of InvestorIdNoLookup)

      Dim cProc As New CommandProc("[GetProcs].[GetInvestorLookup]", {"@InvestorID", "@IsForImport"}, {Nothing, True}, CommandProc.FetchTypes.DataSet)

      cProc.ExecuteReaderLocal(
            Sub(sdr)
              While sdr.Read
                Data.DataFunctions.PopulateList(Of InvestorIdNoLookup)(ReturnList, sdr)
              End While
            End Sub
          )
      Return ReturnList

    End Function
  End Class

End Namespace
