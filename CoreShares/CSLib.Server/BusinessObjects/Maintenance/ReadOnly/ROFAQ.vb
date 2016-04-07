' Generated 07 Apr 2016 14:06 - Singular Systems Object Generator Version 2.1.676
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
  Public Class ROFAQ
    Inherits CSReadOnlyBase(Of ROFAQ)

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
    ''' Gets the Question value
    ''' </summary>
    <Display(Name:="Question", Description:="")>
  Public ReadOnly Property Question() As String
      Get
        Return GetProperty(QuestionProperty)
      End Get
    End Property

    Public Shared AnswerProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Answer, "Answer", "")
    ''' <summary>
    ''' Gets the Answer value
    ''' </summary>
    <Display(Name:="Answer", Description:="")>
  Public ReadOnly Property Answer() As String
      Get
        Return GetProperty(AnswerProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(FAQIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.Question

    End Function

#End Region

#End Region

#Region " Data Access & Factory Methods "

#Region " Silverlight "

#If SILVERLIGHT Then

#End Region

#Region " .NET Data Access "

#Else

#End Region

#Region " .Net Data Access "

    Friend Shared Function GetROFAQ(dr As SafeDataReader) As ROFAQ

      Dim r As New ROFAQ()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(FAQIDProperty, .GetInt32(0))
        LoadProperty(QuestionProperty, .GetString(1))
        LoadProperty(AnswerProperty, .GetString(2))
      End With

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace