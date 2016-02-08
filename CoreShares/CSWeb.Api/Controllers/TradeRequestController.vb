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

    Return GetList(CSLib.Trades.TradeRequestList.GetTradeRequestList())

  End Function




  'Public Function PostTradeRequest(<FromBody()> ByVal Model As Api.Models.TradeRequests.TradeRequest) As APIResponse

  '  If CSLib.Integration.InvestorIntegration.CheckAvailableBalance(CSLib.Security.CSWebSecurity.CurrentIdentity.UserID, Model.Amount) Then

  '    Return Post(Model)
  '  Else

  '    Dim Response As New APIResponse()
  '    Response.GUID = Model.Guid
  '    Response.ObjectType = Model.GetType.Name
  '    Response.Success = False

  '    Dim ae = New APIValidationMessage()
  '    ae.Detail = "insufficient Funds"
  '    ae.PrimaryProperty = "Amount"
  '    Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
  '    ApiErrorList.Add(ae)
  '    Response.APIValidationMessageList = ApiErrorList

  '    Return Response

  '  End If

  'End Function

  Public Function PostPurchase(<FromBody()> ByVal Model As Api.Models.TradeRequests.Purchase) As APIResponse

    Dim Tr = CSLib.Integration.InvestorIntegration.CreatePurchaseTradeRequest(Model.PortfolioID, Model.InstrumentID, Model.PaymentMothodID, Model.Amount)
    Dim Response As New APIResponse()

    If Tr.IsValid Then

    End If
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




