' Generated 17 Jun 2016 10:46 - Singular Systems Object Generator Version 2.1.676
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
  Public Class DocumentRejectionReason
    Inherits CSBusinessBase(Of DocumentRejectionReason)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared DocumentRejectionReasonIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.DocumentRejectionReasonID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property DocumentRejectionReasonID() As Integer
      Get
        Return GetProperty(DocumentRejectionReasonIDProperty)
      End Get
    End Property

    Public Shared DocumentRejectionReasonProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.DocumentRejectionReason, "Document Rejection Reason", "")
    ''' <summary>
    ''' Gets and sets the Document Rejection Reason value
    ''' </summary>
    <Display(Name:="Document Rejection Reason", Description:=""), Required(ErrorMessage:="Document Rejection Reason Required"),
    StringLength(255, ErrorMessage:="Document Rejection Reason cannot be more than 255 characters")>
    Public Property DocumentRejectionReason() As String
      Get
        Return GetProperty(DocumentRejectionReasonProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(DocumentRejectionReasonProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(DocumentRejectionReasonIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.DocumentRejectionReason.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Document Rejection Reason")
        Else
          Return String.Format("Blank {0}", "Document Rejection Reason")
        End If
      Else
        Return Me.DocumentRejectionReason
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

      With AddWebRule(DocumentRejectionReasonProperty) 'checks Document Rejection Reason Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].DocumentRejectionReason().toLowerCase().trim() == Value.toLowerCase().trim()) {" & vbCrLf &
                              "    CtlError.AddError('Document Rejection Reason must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With

    End Sub

#End Region

#Region " Data Access & Factory Methods "

#Region " Common "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewDocumentRejectionReason() method.

    End Sub

    Public Shared Function NewDocumentRejectionReason() As DocumentRejectionReason

      Return DataPortal.CreateChild(Of DocumentRejectionReason)()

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

    Friend Shared Function GetDocumentRejectionReason(dr As SafeDataReader) As DocumentRejectionReason

      Dim d As New DocumentRejectionReason()
      d.Fetch(dr)
      Return d

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(DocumentRejectionReasonIDProperty, .GetInt32(0))
          LoadProperty(DocumentRejectionReasonProperty, .GetString(1))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Friend Sub Insert()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "InsProcs.insDocumentRejectionReason"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Friend Sub Update()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "UpdProcs.updDocumentRejectionReason"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Protected Overrides Sub InsertUpdate(cm As SqlCommand)

      If Me.IsSelfDirty Then

        With cm
          .CommandType = CommandType.StoredProcedure

          Dim paramDocumentRejectionReasonID As SqlParameter = .Parameters.Add("@DocumentRejectionReasonID", SqlDbType.Int)
          paramDocumentRejectionReasonID.Value = GetProperty(DocumentRejectionReasonIDProperty)
          If Me.IsNew Then
            paramDocumentRejectionReasonID.Direction = ParameterDirection.Output
          End If
          .Parameters.AddWithValue("@DocumentRejectionReason", GetProperty(DocumentRejectionReasonProperty))

          .ExecuteNonQuery()

          If Me.IsNew Then
            LoadProperty(DocumentRejectionReasonIDProperty, paramDocumentRejectionReasonID.Value)
          End If
          ' update child objects
          ' mChildList.Update()
          MarkOld()
        End With
      Else
      End If

    End Sub

    Friend Sub DeleteSelf()

      ' if we're not dirty then don't update the database
      If Me.IsNew Then Exit Sub

      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "DelProcs.delDocumentRejectionReason"
        cm.CommandType = CommandType.StoredProcedure
        cm.Parameters.AddWithValue("@DocumentRejectionReasonID", GetProperty(DocumentRejectionReasonIDProperty))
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