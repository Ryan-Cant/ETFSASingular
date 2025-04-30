' Generated 07 Sep 2015 12:02 - Singular Systems Object Generator Version 2.2.677
Imports Csla.Data
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Maintenance

  <Serializable()>
  Public Class InvestorType
    Inherits ETBusinessBase(Of InvestorType)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared InvestorTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorTypeID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property InvestorTypeID() As Integer
      Get
        Return GetProperty(InvestorTypeIDProperty)
      End Get
    End Property

    Public Shared InvestorTypeNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.InvestorTypeName, "Investor Type", "")
    ''' <summary>
    ''' Gets and sets the Investor Type Name value
    ''' </summary>
    <Display(Name:="Investor Type", Description:=""),
     Required(ErrorMessage:="Investor Type required"),
    StringLength(50, ErrorMessage:="Investor Type cannot be more than 50 characters")>
    Public Property InvestorTypeName() As String
      Get
        Return GetProperty(InvestorTypeNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(InvestorTypeNameProperty, Value)
      End Set
    End Property

    Public Shared WorkflowIDProperty As PropertyInfo(Of Guid) = RegisterProperty(Function(c) c.WorkflowID, "Workflow ID", Guid.Empty)
    ''' <summary>
    ''' Gets the Workflow ID used with KYCDD Registration
    ''' </summary>
    <Display(Name:="Workflow ID", Description:="")>
    Public ReadOnly Property WorkflowID() As Guid
      Get
        Return GetProperty(WorkflowIDProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InvestorTypeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.InvestorTypeName.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Investor Type")
        Else
          Return String.Format("Blank {0}", "Investor Type")
        End If
      Else
        Return Me.InvestorTypeName
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()
      Me.BusinessRules.AddRule(New Singular.Rules.UniqueInCachedList(Of InvestorTypeList, InvestorType)({InvestorTypeNameProperty})) 'server side rule

      With AddWebRule(InvestorTypeNameProperty) 'checks Document Type Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].InvestorTypeName().toLowerCase().trim()  == Value.toLowerCase().trim() ) {" & vbCrLf &
                              "    CtlError.AddError('Investor Type must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With




    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewInvestorType() method.

    End Sub

    Public Shared Function NewInvestorType() As InvestorType

      Return DataPortal.CreateChild(Of InvestorType)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetInvestorType(dr As SafeDataReader) As InvestorType

      Dim i As New InvestorType()
      i.Fetch(dr)
      Return i

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(InvestorTypeIDProperty, .GetInt32(0))
          LoadProperty(InvestorTypeNameProperty, .GetString(1))
          LoadProperty(WorkflowIDProperty, .GetGuid(2))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, InvestorTypeIDProperty)

      cm.Parameters.AddWithValue("@InvestorType", GetProperty(InvestorTypeNameProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(InvestorTypeIDProperty, cm.Parameters("@InvestorTypeID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@InvestorTypeID", GetProperty(InvestorTypeIDProperty))
    End Sub

#End Region

  End Class

End Namespace