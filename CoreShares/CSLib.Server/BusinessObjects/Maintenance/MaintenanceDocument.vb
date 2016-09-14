' Generated 10 May 2016 12:52 - Singular Systems Object Generator Version 2.1.676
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
  Public Class MaintenanceDocument
    Inherits Singular.Documents.DocumentProviderBase(Of MaintenanceDocument)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared MaintenanceDocumentIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.MaintenanceDocumentID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property MaintenanceDocumentID() As Integer
      Get
        Return GetProperty(MaintenanceDocumentIDProperty)
      End Get
    End Property

    'Public Shared DocumentIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.DocumentID, "Document", Nothing)
    ' ''' <summary>
    ' ''' Gets the Document value
    ' ''' </summary>
    '<Display(Name:="Document", Description:="")>
    'Public Property DocumentID() As Integer?
    '  Get
    '    Return GetProperty(DocumentIDProperty)
    '  End Get
    '  Set(value As Integer?)
    '    LoadProperty(DocumentIDProperty, value)
    '  End Set
    'End Property

    Public Shared MaintenanceDocTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.MaintenanceDocTypeID, "Maintenance Doc Type", Nothing)
    ''' <summary>
    ''' Gets the Maintenance Doc Type value
    ''' </summary>
    <Display(Name:="Maintenance Doc Type", Description:=""), Required(ErrorMessage:="Maintenance Document Type Required"), Singular.DataAnnotations.DropDownWeb(GetType(ROMaintenanceDocTypeList))>
    Public Property MaintenanceDocTypeID() As Integer?
      Get
        Return GetProperty(MaintenanceDocTypeIDProperty)
      End Get

      Set(value As Integer?)
        LoadProperty(MaintenanceDocTypeIDProperty, value)
      End Set
    End Property

    Protected Overrides ReadOnly Property DocumentRequired As Boolean
      Get
        Return False
      End Get
    End Property



    Public Shared NameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Name, "Document Name", "")
    ''' <summary>
    ''' Gets and sets the Document Name value
    ''' </summary>
    <Display(Name:="Document Name", Description:="Name of Document within this Document Pack  (Defaults to Document's Name)"),
    StringLength(255, ErrorMessage:="Document Name cannot be more than 255 characters")>
    Public Property Name() As String
      Get
        Return GetProperty(DocumentNameProperty)
      End Get
      Set(ByVal Value As String)
        'SetProperty(NameProperty, Value)
        SetProperty(DocumentNameProperty, Value)
      End Set
    End Property


    '  Public Shared DocumentProperty As PropertyInfo(Of Singular.Documents.TemporaryDocument) = RegisterProperty(Of Singular.Documents.TemporaryDocument)(Function(c) c.Document, "Document")

    '<Singular.DataAnnotations.ObjectProperty(True)>
    'Public Property Document As Singular.Documents.TemporaryDocument
    '  Get
    '    Return GetProperty(DocumentProperty)
    '  End Get
    '  Set(value As Singular.Documents.TemporaryDocument)
    '    SetProperty(DocumentProperty, value)
    '  End Set
    'End Property

    Public Shared ModifiedByProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.ModifiedBy)
    ''' <summary>
    ''' Gets the Modified By value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property ModifiedBy() As Integer?
      Get
        Return GetProperty(ModifiedByProperty)
      End Get
    End Property

    Public Shared ModifiedDateTimeProperty As PropertyInfo(Of SmartDate) = RegisterProperty(Of SmartDate)(Function(c) c.ModifiedDateTime, "Modified Date Time", New SmartDate(DateTime.Now()))
    ''' <summary>
    ''' Gets the Modified Date Time value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property ModifiedDateTime() As SmartDate
      Get
        Return GetProperty(ModifiedDateTimeProperty)
      End Get
    End Property


    Public Shared CreatedByProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.CreatedBy)
    ''' <summary>
    ''' Gets the Created By value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property CreatedBy() As Integer?
      Get
        Return GetProperty(CreatedByProperty)
      End Get
    End Property

    Public Shared CreatedDateTimeProperty As PropertyInfo(Of SmartDate) = RegisterProperty(Of SmartDate)(Function(c) c.CreatedDateTime, "Created Date Time", New SmartDate(DateTime.Now()))
    ''' <summary>
    ''' Gets the Created Date Time value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property CreatedDateTime() As SmartDate
      Get
        Return GetProperty(CreatedDateTimeProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(MaintenanceDocumentIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.DocumentID.ToString().Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Maintenance Document")
        Else
          Return String.Format("Blank {0}", "Maintenance Document")
        End If
      Else
        Return Me.DocumentID.ToString()
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

      'Check duplicate Maintanance Document Type

      'With AddWebRule(MaintenanceDocTypeIDProperty)
      '  .ASyncBusyText = "Checking Maintanance Document Type......"
      '  .ServerRuleFunction = Function(c)
      '                          Dim dl = CommonData.Lists.ROMaintenanceDocTypeList.Where(Function(d) d.MaintenanceDocTypeID = c.MaintenanceDocTypeID).ToList
      '                          If dl.Count > 0 Then
      '                            Return "Maintenance Document Type must be unique"
      '                          End If
      '                          Return ""
      '                        End Function
      'End With

   

      With AddWebRule(MaintenanceDocTypeIDProperty) 'checks Factory Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].MaintenanceDocTypeID() == Value) {" & vbCrLf &
                              "    CtlError.AddError('Maintenance Document Type Name must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With




    End Sub

#End Region

#Region " Data Access & Factory Methods "

#Region " Common "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewMaintenanceDocument() method.

    End Sub

    Public Shared Function NewMaintenanceDocument() As MaintenanceDocument

      Return DataPortal.CreateChild(Of MaintenanceDocument)()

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


    Protected Overrides Sub CallSaveDocument()
      Me.SaveDocument()
    End Sub

    Friend Shared Function GetMaintenanceDocument(dr As SafeDataReader) As MaintenanceDocument


      Dim m As New MaintenanceDocument()
      m.Fetch(dr)
      Return m

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(MaintenanceDocumentIDProperty, .GetInt32(0))
          LoadProperty(DocumentIDProperty, Singular.Misc.ZeroNothing(.GetInt32(1)))
          LoadProperty(MaintenanceDocTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
          LoadProperty(DocumentNameProperty, .GetString(3))
          LoadProperty(CreatedByProperty, Singular.Misc.ZeroNothing(.GetInt32(4)))
          LoadProperty(CreatedDateTimeProperty, .GetSmartDate(5))
          LoadProperty(ModifiedByProperty, Singular.Misc.ZeroNothing(.GetInt32(4)))
          LoadProperty(CreatedDateTimeProperty, .GetSmartDate(5))

          '  LoadProperty(DocumentProperty, New Singular.Documents.TemporaryDocument)
          '  Document.SetDocument(.GetInt32(1), .GetString(3))


        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Public Overrides Sub Insert()


      If Me.MaintenanceDocumentID = 0 Then
        Me.MarkNew()
      End If

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "InsProcs.insMaintenanceDocument"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Public Overrides Sub Update()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "UpdProcs.updMaintenanceDocument"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Protected Overrides Sub InsertUpdate(cm As SqlCommand)

      ' CallSaveDocument()

      If Me.IsSelfDirty Then
        With cm
          .CommandType = CommandType.StoredProcedure

          Dim paramMaintenanceDocumentID As SqlParameter = .Parameters.Add("@MaintenanceDocumentID", SqlDbType.Int)
          paramMaintenanceDocumentID.Value = GetProperty(MaintenanceDocumentIDProperty)
          If Me.IsNew Then
            paramMaintenanceDocumentID.Direction = ParameterDirection.Output
          End If
          '          .Parameters.AddWithValue("@DocumentID", Document.DocumentID)

          .Parameters.AddWithValue("@DocumentID", GetProperty(DocumentIDProperty))
          .Parameters.AddWithValue("@MaintenanceDocTypeID", GetProperty(MaintenanceDocTypeIDProperty))
          '  .Parameters.AddWithValue("@DocumentName", GetProperty(DocumentNameProperty))


          If Not Singular.Misc.IsNullNothing(CSLib.Security.CSWebSecurity.CurrentIdentity) Then
            If Me.IsNew Then
              .Parameters.AddWithValue("@CreatedBy", CSLib.Security.CSWebSecurity.CurrentIdentity.UserID)
            Else
              .Parameters.AddWithValue("@CreatedBy", GetProperty(CreatedByProperty))
            End If
            .Parameters.AddWithValue("@ModifiedBy", CSLib.Security.CSWebSecurity.CurrentIdentity.UserID)
          Else
            .Parameters.AddWithValue("@CreatedBy", GetProperty(CreatedByProperty))
            .Parameters.AddWithValue("@ModifiedBy", GetProperty(ModifiedByProperty))
          End If

          .ExecuteNonQuery()

          If Me.IsNew Then
            LoadProperty(MaintenanceDocumentIDProperty, paramMaintenanceDocumentID.Value)
          End If
          ' update child objects
          ' mChildList.Update()
          MarkOld()
        End With
      Else
      End If

    End Sub

    Public Overrides Sub DeleteSelf()

      ' if we're not dirty then don't update the database
      If Me.IsNew Then Exit Sub

      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "DelProcs.delMaintenanceDocument"
        cm.CommandType = CommandType.StoredProcedure
        cm.Parameters.AddWithValue("@MaintenanceDocumentID", GetProperty(MaintenanceDocumentIDProperty))
        DoDeleteChild(cm)
      End Using

    End Sub

    Protected Overrides Sub DeleteFromDB(cm As SqlCommand)

      If Me.IsNew Then Exit Sub

      cm.ExecuteNonQuery()
      MarkNew()

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace