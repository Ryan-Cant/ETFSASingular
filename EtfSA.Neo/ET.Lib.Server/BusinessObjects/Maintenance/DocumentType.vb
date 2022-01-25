' Generated 13 Jan 2016 15:44 - Singular Systems Object Generator Version 2.2.677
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
  Public Class DocumentType
    Inherits ETBusinessBase(Of DocumentType)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared DocumentTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.DocumentTypeID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property DocumentTypeID() As Integer
      Get
        Return GetProperty(DocumentTypeIDProperty)
      End Get
    End Property

    Public Shared DocumentTypeNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.DocumentTypeName, "Document Type", "")
    ''' <summary>
    ''' Gets and sets the Document Type Name value
    ''' </summary>
    <Display(Name:="Document Type", Description:=""),
     Required(ErrorMessage:="Document Type required"),
    StringLength(50, ErrorMessage:="Document Type cannot be more than 50 characters")>
    Public Property DocumentTypeName() As String
      Get
        Return GetProperty(DocumentTypeNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(DocumentTypeNameProperty, Value)
      End Set
    End Property

    Public Shared BankingDocumentIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.BankingDocumentInd, "Banking Document")
    ''' <summary>
    ''' Gets and sets the Banking Document Ind value
    ''' </summary>
    <Display(Name:="Banking Document?", Description:="Indicates whether this is a banking document")>
    Public Property BankingDocumentInd() As Boolean
      Get
        Return GetProperty(BankingDocumentIndProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(BankingDocumentIndProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(DocumentTypeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.DocumentTypeName.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Document Type")
        Else
          Return String.Format("Blank {0}", "Document Type")
        End If
      Else
        Return Me.DocumentTypeName
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()
      Me.BusinessRules.AddRule(New Singular.Rules.UniqueInCachedList(Of DocumentTypeList, DocumentType)({DocumentTypeNameProperty})) 'server side rule

      With AddWebRule(DocumentTypeNameProperty) 'checks Document Type Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].DocumentTypeName().toLowerCase().trim()  == Value.toLowerCase().trim() ) {" & vbCrLf &
                              "    CtlError.AddError('Document Type must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With


    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewDocumentType() method.

    End Sub

    Public Shared Function NewDocumentType() As DocumentType

      Return DataPortal.CreateChild(Of DocumentType)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetDocumentType(dr As SafeDataReader) As DocumentType

      Dim d As New DocumentType()
      d.Fetch(dr)
      Return d

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(DocumentTypeIDProperty, .GetInt32(0))
          LoadProperty(DocumentTypeNameProperty, .GetString(1))
          LoadProperty(BankingDocumentIndProperty, .GetBoolean(2))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, DocumentTypeIDProperty)

      cm.Parameters.AddWithValue("@DocumentType", GetProperty(DocumentTypeNameProperty))
      cm.Parameters.AddWithValue("@BankingDocumentInd", GetProperty(BankingDocumentIndProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(DocumentTypeIDProperty, cm.Parameters("@DocumentTypeID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@DocumentTypeID", GetProperty(DocumentTypeIDProperty))
    End Sub

#End Region

  End Class

End Namespace