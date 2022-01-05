' Generated 10 May 2016 12:57 - Singular Systems Object Generator Version 2.1.676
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
  Public Class MaintenanceDocType
    Inherits ETBusinessBase(Of MaintenanceDocType)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared MaintenanceDocTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.MaintenanceDocTypeID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property MaintenanceDocTypeID() As Integer
      Get
        Return GetProperty(MaintenanceDocTypeIDProperty)
      End Get
    End Property

    Public Shared MaintenanceDocumentTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.MaintenanceDocumentType, "Maintenance Document Type", "")
    ''' <summary>
    ''' Gets and sets the Maintenance Document Type value
    ''' </summary>
    <Display(Name:="Maintenance Document Type", Description:=""),
    StringLength(50, ErrorMessage:="Maintenance Document Type cannot be more than 50 characters")>
    Public Property MaintenanceDocumentType() As String
      Get
        Return GetProperty(MaintenanceDocumentTypeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(MaintenanceDocumentTypeProperty, Value)
      End Set
    End Property

    Public Shared PublicIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.PublicInd, "Public")
    ''' <summary>
    ''' Gets and sets the Maintenance Document Type value
    ''' </summary>
    <Display(Name:="Public Document?", Description:="Indicates whether this document is visible without being logged in")>
    Public Property PublicInd() As Boolean
      Get
        Return GetProperty(PublicIndProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(PublicIndProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(MaintenanceDocTypeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.MaintenanceDocumentType.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Maintenance Doc Type")
        Else
          Return String.Format("Blank {0}", "Maintenance Doc Type")
        End If
      Else
        Return Me.MaintenanceDocumentType
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

    End Sub

#End Region

#Region " Data Access & Factory Methods "

#Region " Common "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewMaintenanceDocType() method.

    End Sub

    Public Shared Function NewMaintenanceDocType() As MaintenanceDocType

      Return DataPortal.CreateChild(Of MaintenanceDocType)()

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

    Friend Shared Function GetMaintenanceDocType(dr As SafeDataReader) As MaintenanceDocType

      Dim m As New MaintenanceDocType()
      m.Fetch(dr)
      Return m

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(MaintenanceDocTypeIDProperty, .GetInt32(0))
          LoadProperty(MaintenanceDocumentTypeProperty, .GetString(1))
          LoadProperty(PublicIndProperty, .GetBoolean(2))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Friend Sub Insert()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "InsProcs.insMaintenanceDocType"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Friend Sub Update()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "UpdProcs.updMaintenanceDocType"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Protected Overrides Sub InsertUpdate(cm As SqlCommand)

      If Me.IsSelfDirty Then

        With cm
          .CommandType = CommandType.StoredProcedure

          Dim paramMaintenanceDocTypeID As SqlParameter = .Parameters.Add("@MaintenanceDocTypeID", SqlDbType.Int)
          paramMaintenanceDocTypeID.Value = GetProperty(MaintenanceDocTypeIDProperty)
          If Me.IsNew Then
            paramMaintenanceDocTypeID.Direction = ParameterDirection.Output
          End If
          .Parameters.AddWithValue("@MaintenanceDocType", GetProperty(MaintenanceDocumentTypeProperty))
          .Parameters.AddWithValue("@PublicInd", GetProperty(PublicIndProperty))

          .ExecuteNonQuery()

          If Me.IsNew Then
            LoadProperty(MaintenanceDocTypeIDProperty, paramMaintenanceDocTypeID.Value)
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
        cm.CommandText = "DelProcs.delMaintenanceDocType"
        cm.CommandType = CommandType.StoredProcedure
        cm.Parameters.AddWithValue("@MaintenanceDocTypeID", GetProperty(MaintenanceDocTypeIDProperty))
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