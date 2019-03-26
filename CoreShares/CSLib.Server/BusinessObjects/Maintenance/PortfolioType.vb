' Generated 05 Oct 2015 09:59 - Singular Systems Object Generator Version 2.1.676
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
  Public Class PortfolioType
    Inherits CSBusinessBase(Of PortfolioType)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared PortfolioTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.PortfolioTypeID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property PortfolioTypeID() As Integer
      Get
        Return GetProperty(PortfolioTypeIDProperty)
      End Get
    End Property

    Public Shared PortfolioTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.PortfolioType, "Portfolio Type", "")
    ''' <summary>
    ''' Gets and sets the Portfolio Type value
    ''' </summary>
    <Display(Name:="Portfolio Type", Description:=""),
     Required(ErrorMessage:="Portfolio Type required"),
    StringLength(50, ErrorMessage:="Portfolio Type cannot be more than 50 characters")>
    Public Property PortfolioType() As String
      Get
        Return GetProperty(PortfolioTypeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(PortfolioTypeProperty, Value)
      End Set
    End Property

    Public Shared TaxFreeProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.TaxFree, "Tax Free Indicator", False)
    ''' <summary>
    ''' Gets and sets the Watch List I value
    ''' </summary>
    <Display(Name:="Tax Free Indicator", Description:=""),
    Required(ErrorMessage:="Tax Free Indicator required")>
    Public Property TaxFree() As Boolean
      Get
        Return GetProperty(TaxFreeProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(TaxFreeProperty, Value)
      End Set
    End Property

#End Region

#Region " Child Lists "

    Public Shared InstrumentPortfolioTypeListProperty As PropertyInfo(Of InstrumentPortfolioTypeList) = RegisterProperty(Of InstrumentPortfolioTypeList)(Function(c) c.InstrumentPortfolioTypeList, "Instrument List")

    Public ReadOnly Property InstrumentPortfolioTypeList() As InstrumentPortfolioTypeList
      Get
        If GetProperty(InstrumentPortfolioTypeListProperty) Is Nothing Then
          LoadProperty(InstrumentPortfolioTypeListProperty, InstrumentPortfolioTypeList.NewInstrumentPortfolioTypeList())
        End If
        Return GetProperty(InstrumentPortfolioTypeListProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(PortfolioTypeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.PortfolioType.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Portfolio Type")
        Else
          Return String.Format("Blank {0}", "Portfolio Type")
        End If
      Else
        Return Me.PortfolioType
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()
      Me.BusinessRules.AddRule(New Singular.Rules.UniqueInCachedList(Of PortfolioTypeList, PortfolioType)({PortfolioTypeProperty}))' server side rule

      With AddWebRule(PortfolioTypeProperty) 'checks PortfolioType Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].PortfolioType().toLowerCase().trim() == Value.toLowerCase().trim() ) {" & vbCrLf &
                              "    CtlError.AddError('Portfolio Type must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With
    End Sub

#End Region

#Region " Data Access & Factory Methods "

#Region " Common "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewPortfolioType() method.

    End Sub

    Public Shared Function NewPortfolioType() As PortfolioType

      Return DataPortal.CreateChild(Of PortfolioType)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

#End Region

#Region " Silverlight "

#If SILVERLIGHT Then

#End Region

#Region " .NET Data Access "

#Else

#End Region

#Region " .Net Data Access "

    Friend Shared Function GetPortfolioType(dr As SafeDataReader) As PortfolioType

      Dim p As New PortfolioType()
      p.Fetch(dr)
      Return p

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(PortfolioTypeIDProperty, .GetInt32(0))
          LoadProperty(PortfolioTypeProperty, .GetString(1))
          LoadProperty(TaxFreeProperty, .GetBoolean(2))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Friend Sub Insert()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "InsProcs.insPortfolioType"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Friend Sub Update()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "UpdProcs.updPortfolioType"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      'AddPrimaryKeyParam(cm, InvestorBankDetailIDProperty)
      cm.Parameters.Add("@PortfolioTypeID", SqlDbType.Int).Direction = ParameterDirection.Output
      cm.Parameters.AddWithValue("@PortfolioType", GetProperty(PortfolioTypeProperty))
      cm.Parameters.AddWithValue("@TaxFree", GetProperty(TaxFreeProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(PortfolioTypeIDProperty, cm.Parameters("@PortfolioTypeID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()

      If Me.InstrumentPortfolioTypeList IsNot Nothing AndAlso Me.InstrumentPortfolioTypeList.IsDirty Then
        UpdateChild(GetProperty(InstrumentPortfolioTypeListProperty))
      End If

    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@PortfolioTypeID", GetProperty(PortfolioTypeIDProperty))
    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace