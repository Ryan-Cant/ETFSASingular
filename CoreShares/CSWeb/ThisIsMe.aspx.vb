Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class ThisIsMe
  Inherits CSPageBase(Of ThisIsMeVM)

End Class

Public Class ThisIsMeVM
  Inherits CSViewModel(Of ThisIsMeVM)

#Region " Properties "

  Public Shared Property InvestorProperty As Csla.PropertyInfo(Of CSLib.Investors.Investor) = _
  RegisterProperty(Of CSLib.Investors.Investor)(Function(c) c.Investor)

  Public Property Investor As CSLib.Investors.Investor
    Get
      Return GetProperty(InvestorProperty)
    End Get
    Set(value As CSLib.Investors.Investor)
      LoadProperty(InvestorProperty, value)
    End Set
  End Property

  <DisplayName("Investor Status")> _
  Public Property InvestorStatusID As Integer?
    Get
      Return Me.Investor.InvestorStatusID
    End Get
    Set(value As Integer?)
      Me.Investor.SetInvestorStatusID(value)
    End Set
  End Property

  <DisplayName("InvestorID:")> _
  Public Property InvestorID As String = ""

  <DisplayName("TIM Status:")> _
  Public Property TimStatus As String = ""

  <DisplayName("Error:"), Singular.DataAnnotations.TextField(True, True, , 15)> _
  Public Property ErrorText As String

#Region " Address update properties "

  Public Shared mAddressUpdateStatus As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AddressUpdateStatus, "Status", "")
  Public Shared mAddressUpdateError As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AddressUpdateError, "Error", "")

  <DisplayName("Status:")> _
  Property AddressUpdateStatus As String = ""

  <DisplayName("Error:")> _
  Property AddressUpdateError As String = ""

#End Region

#End Region

  Protected Overrides Sub Setup()
    MyBase.Setup()
    Me.Investor = CSLib.Investors.Investor.NewInvestor

  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Command
      Case "Find"
        Me.ErrorText = ""
        WriteError(String.Format("Fetching InvestorID: {0}", Me.InvestorID))
        Me.Investor = CSLib.Investors.Investor.GetInvestor(CInt(InvestorID))
        WriteError(String.Format("Investor: {0} sucessfully fetched", Me.Investor.ToString))

      Case "Check TIM Status"

      Case "Submit to TIM"
        WriteError(String.Format("Begin submitting {0} to ThisIsMe", Me.Investor.ToString))
        Try
          CSLib.Integration.InvestorIntegration.SubmitFICAVerification(Me.Investor, Me.ErrorText)
        Catch ex As Exception
          WriteError(String.Format("Exitted 'Submit to TIM' with error: ", Singular.Debug.RecurseExceptionMessage(ex)))
        End Try
        Me.Investor = CSLib.Investors.Investor.GetInvestor(CInt(InvestorID))
    End Select

  End Sub

  Private Sub WriteError(Text As String, Optional ClearErrorFirst As Boolean = False)
    If ClearErrorFirst Then
      Me.ErrorText = Text
    Else
      Me.ErrorText &= vbCrLf & Text
    End If

  End Sub

End Class