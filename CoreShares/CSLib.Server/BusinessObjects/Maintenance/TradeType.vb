' Generated 17 Dec 2015 11:12 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Maintenance

  <Serializable()> _
  Public Class TradeType
    Inherits CSBusinessBase(Of TradeType)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared TradeTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.TradeTypeID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property TradeTypeID() As Integer
      Get
        Return GetProperty(TradeTypeIDProperty)
      End Get
    End Property

    Public Shared TradeTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.TradeType, "Trade Type", "")
    ''' <summary>
    ''' Gets and sets the Trade Type value
    ''' </summary>
    <Display(Name:="Trade Type", Description:="Trade type (Instruction Type) for the related trade."),
    Required(ErrorMessage:="Trade Type required"),
    StringLength(100, ErrorMessage:="Trade Type cannot be more than 100 characters")>
  Public Property TradeType() As String
      Get
        Return GetProperty(TradeTypeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(TradeTypeProperty, Value)
      End Set
    End Property


    '  Public Shared SaleIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.SaleInd, "Sale", False)
    '  ''' <summary>
    '  ''' Gets and sets the Sale value
    '  ''' </summary>
    '  <Display(Name:="Sale", Description:="Tick indicates that this trade is a sale"),
    '  Required(ErrorMessage:="Sale required")>
    'Public Property SaleInd() As Boolean
    '    Get
    '      Return GetProperty(SaleIndProperty)
    '    End Get
    '    Set(ByVal Value As Boolean)
    '      SetProperty(SaleIndProperty, Value)
    '    End Set
    '  End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(TradeTypeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.TradeType.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Trade Type")
        Else
          Return String.Format("Blank {0}", "Trade Type")
        End If
      Else
        Return Me.TradeType
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

      Me.BusinessRules.AddRule(New Singular.Rules.UniqueInCachedList(Of TradeTypeList, TradeType)({TradeTypeProperty})) 'server side rule

      With AddWebRule(TradeTypeProperty) 'checks Trade Type Duplicates

        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].TradeType().toLowerCase().trim()  == Value.toLowerCase().trim()) {" & vbCrLf &
                              "    CtlError.AddError('Trade Type must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With

    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewTradeType() method.

    End Sub

    Public Shared Function NewTradeType() As TradeType

      Return DataPortal.CreateChild(Of TradeType)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetTradeType(dr As SafeDataReader) As TradeType

      Dim t As New TradeType()
      t.Fetch(dr)
      Return t

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(TradeTypeIDProperty, .GetInt32(0))
          LoadProperty(TradeTypeProperty, .GetString(1))
          'LoadProperty(SaleIndProperty, .GetBoolean(2))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, TradeTypeIDProperty)

      cm.Parameters.AddWithValue("@TradeType", GetProperty(TradeTypeProperty))
      'cm.Parameters.AddWithValue("@SaleInd", GetProperty(SaleIndProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(TradeTypeIDProperty, cm.Parameters("@TradeTypeID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@TradeTypeID", GetProperty(TradeTypeIDProperty))
    End Sub

#End Region

  End Class

End Namespace