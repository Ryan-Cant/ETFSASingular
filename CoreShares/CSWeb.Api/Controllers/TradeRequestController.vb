Imports System.Net
Imports System.Web.Http

Public Class TradeRequestController
  Inherits APIControllerBase(Of CSLib.Trades.TradeBatch, CSLib.Trades.TradeBatchList, Api.Models.TradeRequests.TradeRequest)


	''' <summary>
  ''' This method creats a purchase to be submitted to global when the scheduler runs.
	''' <returns></returns>
	''' <remarks></remarks>
	''' </summary>
  Public Function Purchase(<FromBody()> ByVal Model As Api.Models.TradeRequests.Purchase) As APIResponse
    ' First Check OTP
    Dim OTPCheck = VerifyOTP(Model.OTP)
    If Not OTPCheck.Success Then Return OTPCheck

    Dim tb = CSLib.Integration.InvestorIntegration.CreatePurchaseTradeRequest(Model.PortfolioTypeID, Model.InstrumentID, Model.PaymentMethodID, Model.Amount) ', Model.OTP)
    Dim Response As New APIResponse()


    With tb.TrySave(GetType(CSLib.Trades.TradeBatchList))
      Response.Success = .Success
      Response.GUID = tb.Guid
      If Not .Success Then
        If .Error IsNot Nothing Then
          Throw .Error
        End If

        Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

        APIHelpers.BuildErrorLists(ApiErrorList, tb)

        Response.APIValidationMessageList = ApiErrorList
      End If
    End With


    Return Response


  End Function



	''' <summary>
  ''' This method creats a Sale Request to be submitted to global when the scheduler runs.
	''' <returns></returns>
	''' <remarks></remarks>
	''' </summary>
  Public Function Sale(<FromBody()> ByVal Model As Api.Models.TradeRequests.Sale) As APIResponse
    ' First Check OTP
    Dim OTPCheck = VerifyOTP(Model.OTP)
    If Not OTPCheck.Success Then Return OTPCheck
    Dim tb = CSLib.Integration.InvestorIntegration.CreateSaleTradeRequest(Model.PortfolioTypeID, Model.InstrumentID, Model.Amount)
    Dim Response As New APIResponse()

    With tb.TrySave(GetType(CSLib.Trades.TradeBatchList))
      Response.Success = .Success
      Response.GUID = tb.Guid
      If Not .Success Then
        If .Error IsNot Nothing Then
          Throw .Error
        End If

        Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

        APIHelpers.BuildErrorLists(ApiErrorList, tb)

        Response.APIValidationMessageList = ApiErrorList
      End If
    End With


    Return Response


  End Function



	''' <summary>
  ''' This method is used to transfer one instrument to another.
  '''Currently only used the switch from the Money market Instrument but can be used for any switch. 
	''' <returns></returns>
	''' <remarks></remarks>
	''' </summary>
  Public Function Switch(<FromBody()> ByVal Model As Api.Models.TradeRequests.Switch) As APIResponse
    ' First Check OTP
    Dim OTPCheck = VerifyOTP(Model.OTP)
    If Not OTPCheck.Success Then Return OTPCheck
    'Dim mPercentage As Decimal = 0D
    'If Model.WithdrawAll Then
    '  mPercentage = 100.0
    'End If

    Dim tb = CSLib.Integration.InvestorIntegration.CreateSwitchTradeRequest(Model.PortfolioTypeID, Model.InstrumentID_From, Model.InstrumentID_To, Model.Amount)


    Dim Response As New APIResponse()

    With tb.TrySave(GetType(CSLib.Trades.TradeBatchList))
      Response.Success = .Success
      Response.GUID = tb.Guid
      If Not .Success Then
        If .Error IsNot Nothing Then
          Throw .Error
        End If

        Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

        APIHelpers.BuildErrorLists(ApiErrorList, tb)

        Response.APIValidationMessageList = ApiErrorList
      End If
    End With


    Return Response


  End Function

  Private Function VerifyOTP(OTP As String) As APIResponse

    Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
    Dim result = CSLib.Integration.InvestorIntegration.VerifyOTP(Investor, Uri.EscapeDataString(OTP))

    Dim Response As New APIResponse()
    Response.ObjectType = "VerifyOTP"

    If result = "Success" Then
      Response.Success = True
    Else
      Response.Success = False

      Dim ae = New APIValidationMessage()
      ae.Detail = result
      ae.PrimaryProperty = "OTP"
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      ApiErrorList.Add(ae)
      Response.APIValidationMessageList = ApiErrorList
    End If

    Return Response

  End Function


End Class




