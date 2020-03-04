Imports System.Net
Imports System.Web.Http

Public Class RecurringTradeRequestController
  Inherits APIControllerBase(Of ETLib.Trades.RecurringTradeRequest, ETLib.Trades.RecurringTradeRequestList, Api.Models.RecurringTradeRequest)

  ''' <summary>
  ''' Returns a list of all recurring trade requests for the specified PortfolioTypeID.
  ''' </summary>
  ''' <param name="PortfolioTypeID"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetRecurringTradeRequestList(ByVal PortfolioTypeID As Integer) As List(Of Api.Models.RecurringTradeRequest)

    Dim Investor = ETLib.Investors.Investor.GetInvestor(ETLib.Security.ETWebSecurity.CurrentIdentity.InvestorID)
    Dim Portfolio = ETLib.Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID)
    Dim PortfolioID As Integer? = Nothing
    Dim rtrl As ETLib.Trades.RecurringTradeRequestList
    Dim rtr As ETLib.Trades.RecurringTradeRequest

    'Dim pt = ETLib.CommonData.Lists.PortFolioTypeList.GetItem(PortfolioTypeID)
    'Dim a = ETLib.API.GlobalAPI.Contributions.GetRecurringContribution(Investor.IDNo, pt.TaxFree)

    If Not IsNothing(Portfolio) Then
      PortfolioID = Portfolio.PortfolioID
      rtrl = ETLib.Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList(PortfolioID)
      If Singular.Misc.IsNullNothingOrEmpty(rtrl) OrElse rtrl.Count = 0 Then
        rtrl = ETLib.Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(PortfolioID, True)
      End If
    Else
      PortfolioID = Singular.Misc.ZeroNothing(PortfolioID)
      rtrl = ETLib.Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList(Nothing, Investor.InvestorID)
      If Singular.Misc.IsNullNothingOrEmpty(rtrl) OrElse rtrl.Count = 0 Then
        rtrl = ETLib.Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(Nothing, True, Investor.InvestorID)
      End If
    End If

    Dim RecurringTradeRequestList = New List(Of Api.Models.RecurringTradeRequest)
    If Not Singular.Misc.IsNullNothingOrEmpty(rtrl) AndAlso rtrl.Count >= 1 Then
      'rtr = rtrl(0)

      For Each rtr In rtrl
        For Each Detail In rtr.RecurringTradeRequestDetailList
          Dim RecurringTradeRequest = New Api.Models.RecurringTradeRequest
          RecurringTradeRequest.RecurringTradeRequestID = Detail.GetParent().RecurringTradeRequestID
          RecurringTradeRequest.PortfolioID = Detail.GetParent().PortfolioID
          RecurringTradeRequest.DebitOrderDay = Detail.GetParent().DebitOrderDay
          RecurringTradeRequest.InstrumentID = Detail.InstrumentID
          RecurringTradeRequest.Amount = Detail.Amount
          RecurringTradeRequest.PortfolioTypeID = PortfolioTypeID
          RecurringTradeRequestList.Add(RecurringTradeRequest)
        Next
      Next

    End If

    Return RecurringTradeRequestList

  End Function

  ''' <summary>
  ''' Inserts or Updates the recurring trade request.
  ''' </summary>
  ''' <param name="Model"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function PostRecurringTradeRequest(<FromBody()> ByVal Model As Api.Models.RecurringTradeRequestPost) As APIResponse

    ' First Check OTP
    Dim OTPCheck = APIHelpers.VerifyOTP(Model.OTP)
    If Not OTPCheck.Success Then Return OTPCheck

    Dim rtr = ETLib.Integration.InvestorIntegration.CreateRecurringTradeRequest(Model.PortfolioTypeID, Model.DebitOrderDay, Model.InstrumentID, Model.Amount)
    Dim Response As New APIResponse()


    With rtr.TrySave(GetType(ETLib.Trades.RecurringTradeRequestList))
      Response.Success = .Success
      Response.GUID = rtr.Guid
      If Not .Success Then
        If .Error IsNot Nothing Then
          Throw .Error
        End If

        Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

        APIHelpers.BuildErrorLists(ApiErrorList, rtr)

        Response.APIValidationMessageList = ApiErrorList
      End If
    End With


    Return Response


  End Function

  ''' <summary>This method cancels the recurring Trade requests
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function CancelRecurringTradeRequest(<FromBody()> ByVal Model As Api.Models.RecurringTradeRequestCancel) As APIResponse


    Dim rtr = ETLib.Integration.InvestorIntegration.CancelRecurringTradeRequest(Model.PortfolioTypeID, Model.InstrumentID)

    Dim Response As New APIResponse()

    If rtr Is Nothing Then
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      Dim ApiMessage As New APIValidationMessage

      ApiMessage.Detail = "Recurring Trade Request not found"
      ApiErrorList.Add(ApiMessage)

      Response.APIValidationMessageList = ApiErrorList
      Return Response
    End If

    With rtr.TrySave(GetType(ETLib.Trades.RecurringTradeRequestList))
      Response.Success = .Success
      Response.GUID = rtr.Guid
      If Not .Success Then
        If .Error IsNot Nothing Then
          Throw .Error
        End If


      End If
    End With


    Return Response


  End Function


  ''' <summary>
  ''' Returns all Debit Order Days
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetDebitOrderDaysList() As List(Of Api.Models.DebitOrderDays)

    ' Return Enum to the API
    Dim Dod = System.Enum.GetValues(GetType(ETLib.CommonData.Enums.DebitOrderDays))
    Dim DebitOrderDaysList = New List(Of Api.Models.DebitOrderDays)

    For Each Detail In Dod
      Dim DebitOrderDay = New Api.Models.DebitOrderDays
      DebitOrderDay.DayOfMonth = Detail.GetHashCode
      DebitOrderDay.Description = Detail.ToString
      DebitOrderDaysList.Add(DebitOrderDay)
    Next

    Return DebitOrderDaysList

  End Function

End Class
