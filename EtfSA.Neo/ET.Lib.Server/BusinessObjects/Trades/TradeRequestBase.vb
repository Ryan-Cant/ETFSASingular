Imports System.ComponentModel.DataAnnotations

Namespace Trades
  <Serializable()>
  Public MustInherit Class TradeRequestBase(Of T As TradeRequestBase(Of T))
    Inherits SingularBusinessBase(Of T)

#Region " Properties "

    Public Shared SubmittedDateTimeProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.SubmittedDateTime, "Submitted Date Time", CType(Nothing, DateTime?))
    ''' <summary>
    ''' Gets and sets the Submitted Date Time value
    ''' </summary>
    <Display(Name:="Submitted Date Time", Description:="Date the Trade request was successfully submitted to Global.")>
    Public Property SubmittedDateTime As DateTime?
      Get
        Return GetProperty(SubmittedDateTimeProperty)
      End Get
      Set(Value As DateTime?)
        SetProperty(SubmittedDateTimeProperty, Value)
      End Set
    End Property

    Public Shared SourceOfFundsIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.SourceOfFundsID, "Source Of Funds")
    ''' <summary>
    ''' Gets and sets the Source of Funds ID
    ''' </summary>
    <Display(Name:="Source of Funds", Description:="An ID reference of the selected Source of Funds")>
    Public Property SourceOfFundsID As Integer?
      Get
        Return GetProperty(SourceOfFundsIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(SourceOfFundsIDProperty, Value)
      End Set
    End Property

    Public Shared SourceOfFundsAdditionalInfoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.SourceOfFundsAdditionalInfo, "Source Of Funds Additional Info", "")
    ''' <summary>
    ''' Gets and sets the Source of Funds Additional Info value
    ''' </summary>
    <Display(Name:="Source of Funds Additional", Description:="Source of Funds Additional Info when required")>
    Public Property SourceOfFundsAdditionalInfo As String
      Get
        Return GetProperty(SourceOfFundsAdditionalInfoProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(SourceOfFundsAdditionalInfoProperty, Value)
      End Set
    End Property

#End Region

  End Class

End Namespace