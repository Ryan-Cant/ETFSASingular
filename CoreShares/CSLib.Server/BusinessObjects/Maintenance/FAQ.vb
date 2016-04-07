' Generated 07 Apr 2016 14:02 - Singular Systems Object Generator Version 2.1.676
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
  Public Class FAQ
    Inherits CSBusinessBase(Of FAQ)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared FAQIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.FAQID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property FAQID() As Integer
      Get
        Return GetProperty(FAQIDProperty)
      End Get
    End Property

    Public Shared QuestionProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Question, "Question", "")
    ''' <summary>
    ''' Gets and sets the Question value
    ''' </summary>
    <Display(Name:="Question", Description:=""), Required(ErrorMessage:="Question Required"), Singular.DataAnnotations.TextField(True, True, 4)>
    Public Property Question() As String
      Get
        Return GetProperty(QuestionProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(QuestionProperty, Value)
      End Set
    End Property

    Public Shared AnswerProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Answer, "Answer", "")
    ''' <summary>
    ''' Gets and sets the Answer value
    ''' </summary>
    <Display(Name:="Answer", Description:=""), Required(ErrorMessage:="Answer Required"), Singular.DataAnnotations.TextField(True, True, 4)>
    Public Property Answer() As String
      Get
        Return GetProperty(AnswerProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(AnswerProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(FAQIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.Question.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "FAQ")
        Else
          Return String.Format("Blank {0}", "FAQ")
        End If
      Else
        Return Me.Question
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
      'Set any variables here, not in the constructor or NewFAQ() method.

    End Sub

    Public Shared Function NewFAQ() As FAQ

      Return DataPortal.CreateChild(Of FAQ)()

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

    Friend Shared Function GetFAQ(dr As SafeDataReader) As FAQ

      Dim f As New FAQ()
      f.Fetch(dr)
      Return f

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(FAQIDProperty, .GetInt32(0))
          LoadProperty(QuestionProperty, .GetString(1))
          LoadProperty(AnswerProperty, .GetString(2))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Friend Sub Insert()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "InsProcs.insFAQ"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Friend Sub Update()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "UpdProcs.updFAQ"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Protected Overrides Sub InsertUpdate(cm As SqlCommand)

      If Me.IsSelfDirty Then

        With cm
          .CommandType = CommandType.StoredProcedure

          Dim paramFAQID As SqlParameter = .Parameters.Add("@FAQID", SqlDbType.Int)
          paramFAQID.Value = GetProperty(FAQIDProperty)
          If Me.IsNew Then
            paramFAQID.Direction = ParameterDirection.Output
          End If
          .Parameters.AddWithValue("@Question", GetProperty(QuestionProperty))
          .Parameters.AddWithValue("@Answer", GetProperty(AnswerProperty))

          .ExecuteNonQuery()

          If Me.IsNew Then
            LoadProperty(FAQIDProperty, paramFAQID.Value)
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
        cm.CommandText = "DelProcs.delFAQ"
        cm.CommandType = CommandType.StoredProcedure
        cm.Parameters.AddWithValue("@FAQID", GetProperty(FAQIDProperty))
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