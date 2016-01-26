' Generated 26 Jan 2016 21:27 - Singular Systems Object Generator Version 2.2.677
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
  Public Class ROProvince
    Inherits CSReadOnlyBase(Of ROProvince)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared ProvinceIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.ProvinceID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property ProvinceID() As Integer
      Get
        Return GetProperty(ProvinceIDProperty)
      End Get
    End Property

    Public Shared ProvinceProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Province, "Province", "")
    ''' <summary>
    ''' Gets the Province value
    ''' </summary>
    <Display(Name:="Province", Description:="")>
  Public ReadOnly Property Province() As String
      Get
        Return GetProperty(ProvinceProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(ProvinceIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.Province

    End Function

#End Region

#End Region

#Region " Data Access & Factory Methods "

    Friend Shared Function GetROProvince(dr As SafeDataReader) As ROProvince

      Dim r As New ROProvince()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(ProvinceIDProperty, .GetInt32(0))
        LoadProperty(ProvinceProperty, .GetString(1))
      End With

    End Sub

#End Region

  End Class

End Namespace