Imports System.Net
Imports System.Web.Http

Public Class PortfolioController
  Inherits APIControllerBase(Of CSLib.Investors.Portfolio, CSLib.Investors.PortfolioList, Api.Models.Portfolio)

  ''' <summary>
  ''' Returns a single Portfolio based on the GUID supplied.
  ''' </summary>
  ''' <param name="guidString"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetPortfolio(ByVal guidString As String) As Api.Models.Portfolio

    Return GetItem(CSLib.Integration.InvestorIntegration.GetPortfolioObject(guidString))

  End Function

  ''' <summary>
  ''' Returns all Portfolios for the Logged in Investor.
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetPortfolioList() As List(Of Api.Models.Portfolio)

    Return GetList(CSLib.Investors.PortfolioList.GetPortfolioList())

  End Function

  ''' <summary>
  ''' Creates a new Portfolio of the Portfolio Type specified in the request.
  ''' </summary>
  ''' <param name="Model"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function PostPortfolio(<FromBody()> ByVal Model As Api.Models.PostPortfolio) As APIResponse

    Dim PortfolioModel = New Api.Models.Portfolio
    PortfolioModel.PortfolioTypeID = Model.PortfolioTypeID

    Return Post(PortfolioModel)

  End Function


  ''' <summary>
  ''' This method will populate the specified portfolio's Terms Accepted Date, 
  ''' provided a valid user password is supplied.
  ''' </summary>
  ''' <param name="Model"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function PutPortfolioSign(<FromBody()> ByVal Model As Api.Models.PortfolioSign) As APIResponse

    Dim Response As New APIResponse()
    Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

    ' Verify Password
    Dim Validated As Boolean = CSLib.Integration.InvestorIntegration.ValidateUserPassword(CSLib.Security.CSWebSecurity.CurrentIdentity.UserID, Model.Password)

    If Validated Then

      Dim PortfolioList = CSLib.Investors.PortfolioList.GetPortfolioList(Model.Guid)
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

  ''' <summary>
  ''' Creates a new Portfolio of the Portfolio Type specified in the request.
  ''' And then populates the portfolio's Terms Accepted Date, 
  ''' provided a valid user password is supplied.
  ''' </summary>
  ''' <param name="Model"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function PortfolioOpenAndSign(<FromBody()> ByVal Model As Api.Models.PortfolioOpenAndSign) As APIResponse

    Dim Response As New APIResponse()
    Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

    ' Verify Password
    Dim Validated As Boolean = CSLib.Integration.InvestorIntegration.ValidateUserPassword(CSLib.Security.CSWebSecurity.CurrentIdentity.UserID, Model.Password)

    If Validated Then

      Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)

      Dim NewPortfolioGuid = CSLib.Integration.InvestorIntegration.CreateAndSignPortfolio(Investor, Model.PortfolioTypeID)

      If NewPortfolioGuid <> Guid.Empty Then

        Response.Success = True
        Response.GUID = NewPortfolioGuid
        'If Not .Success Then
        '  If .Error IsNot Nothing Then
        '    Throw .Error
        '  End If

        '  APIHelpers.BuildErrorLists(ApiErrorList, Portfolio)
        '  Response.APIValidationMessageList = ApiErrorList

        'End If
        'End With
      Else
        Throw New HttpException(409, "Portfolio already exists")
      End If
      Return Response
    Else
      Throw New HttpException(401, "Unauthorised")
    End If

  End Function

  ''' <summary>
  ''' Returns the specified Portfolio's balance from Global.
  ''' </summary>
  ''' <param name="guidString"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetPortfolioBalance(ByVal guidString As String) As Api.Models.PortfolioBalance

    Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
    Dim Portfolio = CSLib.Integration.InvestorIntegration.GetPortfolioObject(guidString)
    Dim InvestorPortfolioBalance = CSLib.Integration.InvestorIntegration.GetInvestorPortfolioBalance(Investor, Portfolio.PortfolioID)

    Dim PortfolioBalance = New Api.Models.PortfolioBalance


    APIHelpers.BuildModelFromObject(PortfolioBalance, InvestorPortfolioBalance)

    If Not IsNothing(PortfolioBalance) Then
      With PortfolioBalance
        .PortfolioID = Portfolio.PortfolioID
        .PortfolioTypeID = Portfolio.PortfolioTypeID
        For Each Instrument In InvestorPortfolioBalance.Instruments
          Dim InstrumentBalance = New Api.Models.PortfolioBalance.PortfolioInstrumentBalance
          APIHelpers.BuildModelFromObject(InstrumentBalance, Instrument)
          .Instruments.Add(InstrumentBalance)
        Next
      End With

    End If


    Return PortfolioBalance

  End Function


  'Public Function CloseAccount(<FromBody()> ByVal Model As Api.Models.PortfolioClose) As APIResponse


  '  Dim Response As New APIResponse()
  '  Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

  '  ' Verify Password
  '  Dim Validated As Boolean = CSLib.Integration.InvestorIntegration.ValidateUserPassword(CSLib.Security.CSWebSecurity.CurrentIdentity.UserID, Model.Password)

  '  If Validated Then

  '    Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)

  '    ' Verify OTP and return Response with error if it fails
  '    Dim result = CSLib.Integration.InvestorIntegration.VerifyOTP(Investor, Uri.EscapeDataString(Model.OTP))
  '    If result = 0 Then
  '      Response.ObjectType = "VerifyOTP"
  '      Response.Success = False
  '      Dim ae = New APIValidationMessage()
  '      ae.Detail = "Invalid OTP or OTP Expired"
  '      ae.PrimaryProperty = "OTP"
  '      ApiErrorList.Add(ae)
  '      Response.APIValidationMessageList = ApiErrorList
  '      Return Response
  '    End If

  '    'Now we have a valid password and OTP we can continue to close the account

  '    Dim PortfolioList = CSLib.Investors.PortfolioList.GetPortfolioList(Model.Guid)
  '    Dim Portfolio As CSLib.Investors.Portfolio

  '    If Not PortfolioList Is Nothing AndAlso PortfolioList.Count = 1 Then
  '      Portfolio = PortfolioList(0)
  '      Portfolio.ClosedDate = Now

  '      ' Call the Integration Function here to sell all and terminate the Portfolio
  '      ' TODO:

  '      With Portfolio.TrySave(GetType(CSLib.Investors.PortfolioList))
  '        Response.Success = .Success
  '        Response.GUID = Portfolio.Guid
  '        If Not .Success Then
  '          If .Error IsNot Nothing Then
  '            Throw .Error
  '          End If
  '          APIHelpers.BuildErrorLists(ApiErrorList, Portfolio)
  '          Response.APIValidationMessageList = ApiErrorList
  '        End If
  '      End With

  '      Return Response

  '    Else
  '      Throw New HttpException(404, "Not Found1")
  '    End If
  '  Else
  '    Throw New HttpException(401, "Unauthorised1")
  '  End If

  'End Function

  'Public Sub DeletePortfolio(ByVal guidString As String)

  '  Delete(CSLib.Integration.InvestorIntegration.GetPortfolioObject(guidString))

  'End Sub


End Class
