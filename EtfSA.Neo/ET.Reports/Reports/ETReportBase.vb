Imports Singular

Public MustInherit Class ETReportBase(Of RC As Reporting.ReportCriteria)
  Inherits Reporting.ReportBase(Of RC)

  Public Overrides ReadOnly Property ReportName As String

  Protected Overrides Sub ModifyDataSet(DataSet As DataSet)
    Dim InfoTable = DataSet.Tables("Information")

    If InfoTable IsNot Nothing Then

      Dim Col As New DataColumn("etfSALogo", GetType(Byte())) With {
          .AllowDBNull = True
        }
      InfoTable.Columns.Add(Col)
      'InfoTable.Rows(0)(Col) = ImageToByteArray(If(EESELib.TradeEngine.Market.IsOTC, My.Resources.OTCExpressLogo, My.Resources.EESELogo))

    End If
  End Sub

  Protected Overrides Sub SetupCommandProc(cmd As CommandProc)
    Throw New NotImplementedException()
  End Sub

End Class
