' Generated 12 Feb 2016 12:29 - Singular Systems Object Generator Version 2.1.676
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace CallCentre

  <Serializable()> _
  Public Class CallType
    Inherits CSBusinessBase(Of CallType)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared CallTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.CallTypeID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property CallTypeID() As Integer
      Get
        Return GetProperty(CallTypeIDProperty)
      End Get
    End Property

    Public Shared CallTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CallType, "Call Type", "")
    ''' <summary>
    ''' Gets and sets the Call Type value
    ''' </summary>
    <Display(Name:="Call Type", Description:="Call Type that the user has answered"),
    Required(ErrorMessage:="Call Type Required"),
    StringLength(100, ErrorMessage:="Call Type cannot be more than 100 characters")>
    Public Property CallType() As String
      Get
        Return GetProperty(CallTypeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(CallTypeProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(CallTypeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.CallType.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Call Type")
        Else
          Return String.Format("Blank {0}", "Call Type")
        End If
      Else
        Return Me.CallType
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()
      Me.BusinessRules.AddRule(New Singular.Rules.UniqueInCachedList(Of CallTypeList, CallType)({CallTypeProperty}))

      With AddWebRule(CallTypeProperty) 'checks Call Type Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].CallType().toLowerCase().trim() == Value.toLowerCase().trim()) {" & vbCrLf &
                              "    CtlError.AddError('Call Type must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With

    End Sub

#End Region

#Region " Data Access & Factory Methods "

#Region " Common "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewCallType() method.

    End Sub

    Public Shared Function NewCallType() As CallType

      Return DataPortal.CreateChild(Of CallType)()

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

    Friend Shared Function GetCallType(dr As SafeDataReader) As CallType

      Dim c As New CallType()
      c.Fetch(dr)
      Return c

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(CallTypeIDProperty, .GetInt32(0))
          LoadProperty(CallTypeProperty, .GetString(1))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Friend Sub Insert()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "InsProcs.insCallType"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Friend Sub Update()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "UpdProcs.updCallType"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Protected Overrides Sub InsertUpdate(cm As SqlCommand)

      If Me.IsSelfDirty Then

        With cm
          .CommandType = CommandType.StoredProcedure

          Dim paramCallTypeID As SqlParameter = .Parameters.Add("@CallTypeID", SqlDbType.Int)
          paramCallTypeID.Value = GetProperty(CallTypeIDProperty)
          If Me.IsNew Then
            paramCallTypeID.Direction = ParameterDirection.Output
          End If
          .Parameters.AddWithValue("@CallType", GetProperty(CallTypeProperty))

          .ExecuteNonQuery()

          If Me.IsNew Then
            LoadProperty(CallTypeIDProperty, paramCallTypeID.Value)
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
        cm.CommandText = "DelProcs.delCallType"
        cm.CommandType = CommandType.StoredProcedure
        cm.Parameters.AddWithValue("@CallTypeID", GetProperty(CallTypeIDProperty))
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