' Generated 11 May 2016 12:00 - Singular Systems Object Generator Version 2.2.677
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
  Public Class ROInstrumentRiskRating
    Inherits CSReadOnlyBase(Of ROInstrumentRiskRating)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared InstrumentRiskRatingIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InstrumentRiskRatingID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property InstrumentRiskRatingID() As Integer
      Get
        Return GetProperty(InstrumentRiskRatingIDProperty)
      End Get
    End Property

    Public Shared RiskRatingProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.RiskRating, "Risk Rating", 1)
    ''' <summary>
    ''' Gets the Risk Rating value
    ''' </summary>
    <Display(Name:="Risk Rating", Description:="Risk rating for the instrument.")>
  Public ReadOnly Property RiskRating() As Integer
      Get
        Return GetProperty(RiskRatingProperty)
      End Get
    End Property

    Public Shared DescriptionProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Description, "Description", "")
    ''' <summary>
    ''' Gets the Description value
    ''' </summary>
    <Display(Name:="Description", Description:="Details about the rating")>
  Public ReadOnly Property Description() As String
      Get
        Return GetProperty(DescriptionProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InstrumentRiskRatingIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.Description

    End Function

#End Region

#End Region

#Region " Data Access & Factory Methods "

    Friend Shared Function GetROInstrumentRiskRating(dr As SafeDataReader) As ROInstrumentRiskRating

      Dim r As New ROInstrumentRiskRating()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(InstrumentRiskRatingIDProperty, .GetInt32(0))
        LoadProperty(RiskRatingProperty, .GetInt32(1))
        LoadProperty(DescriptionProperty, .GetString(2))
      End With

    End Sub

#End Region

  End Class

End Namespace