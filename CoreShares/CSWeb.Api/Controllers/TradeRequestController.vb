Imports System.Net
Imports System.Web.Http

Public Class TradeRequestController
  Inherits APIControllerBase(Of CSLib.Trades.TradeBatch, CSLib.Trades.TradeBatchList, Api.Models.TradeRequests.TradeRequest)

  'Public Function GetTradeRequest(ByVal guidString As String) As Api.Models.TradeRequests.TradeRequest

  '  'TODO: do some magic here to get the batch to return a trade request
  '  Dim TradeBatchList As CSLib.Trades.TradeBatchList = CSLib.Trades.TradeBatchList.GetTradeBatchList(guidString)
  '  Dim TradeBatch As CSLib.Trades.TradeBatch = Nothing
  '  If TradeBatchList.Count > 0 Then
  '    TradeBatch = TradeBatchList(0)
  '  End If

  '  Return GetItem(TradeBatch)

  'End Function

  'Public Function GetTradeRequestList() As List(Of Api.Models.TradeRequests.TradeRequest)

  '  'TODO: do some magic here to get the batch to return a trade request


  '  Return GetList(CSLib.Trades.TradeBatchList.GetTradeBatchList())

  'End Function




	''' <summary>
	''' 	''' 	''' ????????????????????????????????????????????????????
	''' <returns></returns>
	''' <remarks></remarks>
	''' </summary>
  Public Function Purchase(<FromBody()> ByVal Model As Api.Models.TradeRequests.Purchase) As APIResponse

    Dim tb = CSLib.Integration.InvestorIntegration.CreatePurchaseTradeRequest(Model.PortfolioTypeID, Model.InstrumentID, Model.PaymentMethodID, Model.Amount)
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
	''' ????????????????????????????????????????????????????
	''' <returns></returns>
	''' <remarks></remarks>
	''' </summary>
  Public Function Sale(<FromBody()> ByVal Model As Api.Models.TradeRequests.Sale) As APIResponse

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
	''' ????????????????????????????????????????????????????
	''' <returns></returns>
	''' <remarks></remarks>
	''' </summary>
  Public Function Switch(<FromBody()> ByVal Model As Api.Models.TradeRequests.Switch) As APIResponse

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

  'Public Function DepositFunds(<FromBody()> ByVal Model As Api.Models.TradeRequests.Withdrawal) As APIResponse

  '  Dim Tr = CSLib.Integration.InvestorIntegration.CreateDepositTradeRequest(Model.PortfolioID, Model.Amount)


  '  Dim Response As New APIResponse()

  '  With Tr.TrySave(GetType(CSLib.Trades.TradeRequestList))
  '    Response.Success = .Success
  '    Response.GUID = Tr.Guid
  '    If Not .Success Then
  '      If .Error IsNot Nothing Then
  '        Throw .Error
  '      End If

  '      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

  '      APIHelpers.BuildErrorLists(ApiErrorList, Tr)

  '      Response.APIValidationMessageList = ApiErrorList
  '    End If
  '  End With


  '  Return Response


  'End Function

End Class




