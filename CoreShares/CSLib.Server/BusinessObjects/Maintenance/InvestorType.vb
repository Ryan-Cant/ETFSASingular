' Generated 07 Sep 2015 12:02 - Singular Systems Object Generator Version 2.2.677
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
  Public Class InvestorType
    Inherits CSBusinessBase(Of InvestorType)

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

    Public Shared InvestorTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.InvestorType, "Investor Type", "")
    ''' <summary>
    ''' Gets and sets the Investor Type value
    ''' </summary>
    <Display(Name:="Investor Type", Description:=""),
     Required(ErrorMessage:="Investor Type required"),
    StringLength(50, ErrorMessage:="Investor Type cannot be more than 50 characters")>
    Public Property InvestorType() As String
      Get
        Return GetProperty(InvestorTypeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(InvestorTypeProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InvestorTypeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.InvestorType.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Investor Type")
        Else
          Return String.Format("Blank {0}", "Investor Type")
        End If
      Else
        Return Me.InvestorType
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()
      Me.BusinessRules.AddRule(New Singular.Rules.UniqueInCachedList(Of InvestorTypeList, InvestorType)({InvestorTypeProperty})) 'server side rule

      With AddWebRule(InvestorTypeProperty) 'checks Document Type Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].InvestorType().toLowerCase().trim()  == Value.toLowerCase().trim() ) {" & vbCrLf &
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
          LoadProperty(InvestorTypeProperty, .GetString(1))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, InvestorTypeIDProperty)

      cm.Parameters.AddWithValue("@InvestorType", GetProperty(InvestorTypeProperty))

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