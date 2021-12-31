Public Class InvestorEdit
  Inherits ETPageBase(Of InvestorsVM)

  Public Class InvestorsVM
    Inherits ETViewModel(Of InvestorsVM)

    <System.ComponentModel.DisplayName("ID No")>
    Public Property FindIDNo As String

    Public Property InvestorList As [Lib].Investors.InvestorList
    Public Property SelectedInvestor As [Lib].Investors.Investor

    Public Shared TabIndexProperty As Csla.PropertyInfo(Of Integer) = RegisterSProperty(Of Integer)(Function(c) c.TabIndex)
    Public Property TabIndex As Integer

    '<Singular.Web.WebCallable()>
    'Private Shared Function Save(Investor As [Lib].Investors.Investor)
    '  Return Investor.TrySave()
    'End Function

    Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
      MyBase.HandleCommand(Command, CommandArgs)

      Select Case Command
        Case "Find"
          InvestorList = [Lib].Investors.InvestorList.GetInvestorList(IDNo:=CommandArgs.ClientArgs)
        Case "Save"
          SelectedInvestor.TrySave(GetType([Lib].Investors.InvestorList))
      End Select
    End Sub
  End Class
End Class