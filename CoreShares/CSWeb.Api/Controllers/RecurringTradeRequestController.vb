Imports System.Net
Imports System.Web.Http

Public Class RecurringTradeRequestController
  Inherits APIControllerBase(Of CSLib.Trades.RecurringTradeRequest, CSLib.Trades.RecurringTradeRequestList, Api.Models.RecurringTradeRequest)

  Public Function PostRecurringTradeRequest(<FromBody()> ByVal Model As Api.Models.RecurringTradeRequest) As APIResponse

    Dim rtr = CSLib.Integration.InvestorIntegration.CreateRecurringTradeRequest(Model.PortfolioID, Model.DebitOrderDate, Model.InstrumentID, Model.Amount)
    Dim Response As New APIResponse()


    With rtr.TrySave(GetType(CSLib.Trades.RecurringTradeRequestList))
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

End Class
