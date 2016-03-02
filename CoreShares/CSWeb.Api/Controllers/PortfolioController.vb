Imports System.Net
Imports System.Web.Http

Public Class PortfolioController
  Inherits APIControllerBase(Of CSLib.Investors.Portfolio, CSLib.Investors.PortfolioList, Api.Models.Portfolio)

  Public Function GetPortfolio(ByVal guidString As String) As Api.Models.Portfolio

    Return GetItem(GetPortfolioObject(guidString))

  End Function

  Public Function GetPortfolioList() As List(Of Api.Models.Portfolio)

    Return GetList(CSLib.Investors.PortfolioList.GetPortfolioList())

  End Function

  Public Function PostPortfolio(<FromBody()> ByVal Model As Api.Models.Portfolio) As APIResponse

    Return Post(Model)

  End Function

  Public Function PutPortfolioSign(ByVal guidString As String, <FromBody()> ByVal Model As Api.Models.PortfolioSign) As APIResponse


    Dim Response As New APIResponse()
    Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

    ' Verify Password
    Dim Validated As Boolean = CSLib.Integration.InvestorIntegration.ValidateUserPassword(CSLib.Security.CSWebSecurity.CurrentIdentity.UserID, Model.Password)

    If Validated Then

      Dim PortfolioList = CSLib.Investors.PortfolioList.GetPortfolioList(Nothing, Model.PortfolioID)
      Dim Portfolio As CSLib.Investors.Portfolio

      If PortfolioList.Count = 1 Then
        Portfolio = PortfolioList(0)
        Portfolio.TermsAcceptedDate = Now()

        With Portfolio.TrySave(GetType(CSLib.Investors.PortfolioList))
          Response.Success = .Success
          Response.GUID = Portfolio.Guid
          If Not .Success Then
            If .Error IsNot Nothing Then
              Throw .Error
            End If

            APIHelpers.BuildErrorLists(ApiErrorList, Portfolio)
            Response.APIValidationMessageList = ApiErrorList

          End If
        End With
      Else
        Throw New HttpException(404, "Not Found")
      End If
      Return Response
    Else
      Throw New HttpException(401, "Unauthorised")
    End If

  End Function

  Public Sub DeletePortfolio(ByVal guidString As String)

    Delete(GetPortfolioObject(guidString))

  End Sub


  Private Function GetPortfolioObject(guidString As String) As CSLib.Investors.Portfolio
    Return CSLib.Investors.PortfolioList.GetPortfolioList(Guid.Parse(guidString)).GetItem(Guid.Parse(guidString))
  End Function


  Public Function GetPortfolioBalance(ByVal guidString As String) As Api.Models.PortfolioBalance

    Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
    Dim Portfolio = GetPortfolioObject(guidString)
    Dim InvestorPortfolioBalance = CSLib.Integration.InvestorIntegration.GetInvestorPortfolioBalance(Investor, Portfolio.PortfolioID)

    Dim PortfolioBalance = New Api.Models.PortfolioBalance


    APIHelpers.BuildModelFromObject(PortfolioBalance, InvestorPortfolioBalance)

    'If Not IsNothing(PortfolioBalance) Then
    '  With PortfolioBalance
    '    For Each Instrument In InvestorPortfolioBalance.Instruments
    '      Dim InstrumentBalance = New Api.Models.PortfolioBalance.PortfolioInstrumentBalance
    '      APIHelpers.BuildModelFromObject(InstrumentBalance, Instrument)
    '      .Instruments.Add(InstrumentBalance)
    '    Next
    '  End With

    'End If


    Return PortfolioBalance

  End Function


End Class
