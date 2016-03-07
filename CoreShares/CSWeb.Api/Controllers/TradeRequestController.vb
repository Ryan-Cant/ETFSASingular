Imports System.Net
Imports System.Web.Http

Public Class TradeRequestController
  Inherits APIControllerBase(Of CSLib.Trades.TradeRequest, CSLib.Trades.TradeRequestList, Api.Models.TradeRequests.TradeRequest)


  Public Function GetTradeRequest(ByVal guidString As String) As Api.Models.TradeRequests.TradeRequest

    Dim tradeRequestList As CSLib.Trades.TradeRequestList = CSLib.Trades.TradeRequestList.GetTradeRequestList(guidString)
    Dim tradeRequest As CSLib.Trades.TradeRequest = Nothing
    If tradeRequestList.Count > 0 Then
      tradeRequest = tradeRequestList(0)
    End If

    Return GetItem(tradeRequest)

  End Function

  Public Function GetTradeRequestList() As List(Of Api.Models.TradeRequests.TradeRequest)

    ' TODO: Remove, Just testing
    ' Issues with fetching Contract from Global.
    CSLib.Scheduler.SchedulerTradeRequestList.SubmitTradesToGlobal()

    Return GetList(CSLib.Trades.TradeRequestList.GetTradeRequestList())

  End Function




  Public Function Purchase(<FromBody()> ByVal Model As Api.Models.TradeRequests.Purchase) As APIResponse

    Dim Tr = CSLib.Integration.InvestorIntegration.CreatePurchaseTradeRequest(Model.PortfolioID, Model.InstrumentID, Model.PaymentMethodID, Model.Amount)
    Dim Response As New APIResponse()


    With Tr.TrySave(GetType(CSLib.Trades.TradeRequestList))
      Response.Success = .Success
      Response.GUID = Tr.Guid
      If Not .Success Then
        If .Error IsNot Nothing Then
          Throw .Error
        End If

        Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

        APIHelpers.BuildErrorLists(ApiErrorList, Tr)

        Response.APIValidationMessageList = ApiErrorList
      End If
    End With


    Return Response


  End Function

  Public Function Sale(<FromBody()> ByVal Model As Api.Models.TradeRequests.Sale) As APIResponse

    Dim Tr = CSLib.Integration.InvestorIntegration.CreateSaleTradeRequest(Model.PortfolioID, Model.InstrumentID, Model.NoOfUnits)
    Dim Response As New APIResponse()

    With Tr.TrySave(GetType(CSLib.Trades.TradeRequestList))
      Response.Success = .Success
      Response.GUID = Tr.Guid
      If Not .Success Then
        If .Error IsNot Nothing Then
          Throw .Error
        End If

        Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

        APIHelpers.BuildErrorLists(ApiErrorList, Tr)

        Response.APIValidationMessageList = ApiErrorList
      End If
    End With


    Return Response


  End Function

  Public Function Withdrawal(<FromBody()> ByVal Model As Api.Models.TradeRequests.Withdrawal) As APIResponse

    Dim mPercentage As Decimal = 0D
    If Model.WithdrawAll Then
      mPercentage = 100.0
    End If


    Dim Tr = CSLib.Integration.InvestorIntegration.CreateWithdrawalTradeRequest(Model.PortfolioID, Model.Amount, mPercentage)


    Dim Response As New APIResponse()

    With Tr.TrySave(GetType(CSLib.Trades.TradeRequestList))
      Response.Success = .Success
      Response.GUID = Tr.Guid
      If Not .Success Then
        If .Error IsNot Nothing Then
          Throw .Error
        End If

        Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

        APIHelpers.BuildErrorLists(ApiErrorList, Tr)

        Response.APIValidationMessageList = ApiErrorList
      End If
    End With


    Return Response


  End Function

  Public Function DepositFunds(<FromBody()> ByVal Model As Api.Models.TradeRequests.Withdrawal) As APIResponse

    Dim Tr = CSLib.Integration.InvestorIntegration.CreateDepositTradeRequest(Model.PortfolioID, Model.Amount)


    Dim Response As New APIResponse()

    With Tr.TrySave(GetType(CSLib.Trades.TradeRequestList))
      Response.Success = .Success
      Response.GUID = Tr.Guid
      If Not .Success Then
        If .Error IsNot Nothing Then
          Throw .Error
        End If

        Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

        APIHelpers.BuildErrorLists(ApiErrorList, Tr)

        Response.APIValidationMessageList = ApiErrorList
      End If
    End With


    Return Response


  End Function

End Class




