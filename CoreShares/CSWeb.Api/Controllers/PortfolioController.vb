Imports System.Net
Imports System.Web.Http

Public Class PortfolioController
  Inherits APIControllerBase(Of CSLib.Investors.Portfolio, CSLib.Investors.PortfolioList, Api.Models.Portfolio)

  ''' <summary>
  ''' Returns a single Portfolio based on the PortfolioTypeID supplied.
  ''' </summary>
  ''' <param name="PortfolioTypeID"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetPortfolio(ByVal PortfolioTypeID As Integer) As Api.Models.Portfolio


    Return GetItem(CSLib.Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID))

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

      Dim Portfolio = CSLib.Integration.InvestorIntegration.GetPortfolioObject(Model.PortfolioTypeID)

      If Portfolio IsNot Nothing Then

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
      Throw New HttpException(403, "Invalid Password")
    End If

  End Function

  ''' <summary>
  ''' This method will set the Reinvest dividends indicator
  ''' </summary>
  ''' <param name="Model"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function PutReinvestDividends(<FromBody()> ByVal Model As Api.Models.PortfolioReinvestDividends) As APIResponse

    Dim Response As New APIResponse()
    Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

    Dim Portfolio = CSLib.Integration.InvestorIntegration.GetPortfolioObject(Model.PortfolioTypeID)
    If Portfolio IsNot Nothing Then

      Portfolio.ReinvestDividends = Model.ReinvestDividends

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


  End Function

  ''' <summary>
  ''' Creates a new Portfolio of the Portfolio Type specified in the request.
  ''' And then populates the portfolio's Terms Accepted Date, 
  ''' provided a valid user password is supplied.
  ''' </summary>
  ''' <param name="Model"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function PortfolioOpenAndSign(<FromBody()> ByVal Model As Api.Models.PortfolioSign) As APIResponse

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
      Throw New HttpException(403, "Invalid Password")
    End If

  End Function

  ''' <summary>
	''' Returns the specified Portfolio's balance from Global based on the PortfolioTypeID supplied.
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetPortfolioBalance(ByVal PortfolioTypeID As Integer) As Api.Models.PortfolioBalance


    Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
    Dim Portfolio = CSLib.Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID)
    Dim InvestorPortfolioBalance = CSLib.Integration.InvestorIntegration.GetInvestorPortfolioBalance(Investor, Portfolio.PortfolioID)

    '' TODO: Move this to CSLib.Integration.InvestorIntegration.GetInvestorPortfolioBalance
    'Dim TaxFree = CSLib.CommonData.Lists.PortFolioTypeList.GetItem(Portfolio.PortfolioTypeID).TaxFree
    'Dim ROTranSummary = CSLib.Investors.ROTransactionSummaryList.GetROTransactionSummaryList(Investor.IDNo, TaxFree)
    'Dim NetContributions = ROTranSummary.GetNetAmount()

    Dim PortfolioBalance = New Api.Models.PortfolioBalance


    APIHelpers.BuildModelFromObject(PortfolioBalance, InvestorPortfolioBalance)

    If Not IsNothing(PortfolioBalance) Then
      With PortfolioBalance
        .PortfolioID = Portfolio.PortfolioID
        .PortfolioTypeID = Portfolio.PortfolioTypeID
        '.NetContributions = NetContributions
        For Each Instrument In InvestorPortfolioBalance.Instruments
          Dim InstrumentBalance = New Api.Models.PortfolioBalance.PortfolioInstrumentBalance
          APIHelpers.BuildModelFromObject(InstrumentBalance, Instrument)
          Dim currInstrument = CSLib.CommonData.Lists.InstrumentList.GetItemByInstrumentCode(Instrument.InstrumentCode)
          If currInstrument IsNot Nothing Then
            InstrumentBalance.HasTradeCosts = currInstrument.HasTradeCosts
          End If
          .Instruments.Add(InstrumentBalance)
        Next
      End With

    End If


    Return PortfolioBalance

  End Function


End Class
