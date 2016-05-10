' Generated 11 May 2016 00:44 - Singular Systems Object Generator Version 2.2.677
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
  Public Class InstrumentRiskRating
    Inherits CSBusinessBase(Of InstrumentRiskRating)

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
    ''' Gets and sets the Risk Rating value
    ''' </summary>
    <Display(Name:="Risk Rating", Description:="Risk rating for the instrument."),
    Required(ErrorMessage:="Risk Rating required")>
  Public Property RiskRating() As Integer
      Get
        Return GetProperty(RiskRatingProperty)
      End Get
      Set(ByVal Value As Integer)
        SetProperty(RiskRatingProperty, Value)
      End Set
    End Property

    Public Shared DescriptionProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Description, "Description", "")
    ''' <summary>
    ''' Gets and sets the Description value
    ''' </summary>
    <Display(Name:="Description", Description:="Details about the rating"),
    StringLength(255, ErrorMessage:="Description cannot be more than 255 characters")>
  Public Property Description() As String
      Get
        Return GetProperty(DescriptionProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(DescriptionProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InstrumentRiskRatingIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.Description.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Instrument Risk Rating")
        Else
          Return String.Format("Blank {0}", "Instrument Risk Rating")
        End If
      Else
        Return Me.Description
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      'MyBase.AddBusinessRules()
      'ValidationRules.AddRule(AddressOf Singular.CSLALib.Rules.CompareValue, New Singular.CSLALib.Rules.Args.CompareValueArgs("RiskRating", 0, ">"))

    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewInstrumentRiskRating() method.

    End Sub

    Public Shared Function NewInstrumentRiskRating() As InstrumentRiskRating

      Return DataPortal.CreateChild(Of InstrumentRiskRating)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetInstrumentRiskRating(dr As SafeDataReader) As InstrumentRiskRating

      Dim i As New InstrumentRiskRating()
      i.Fetch(dr)
      Return i

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(InstrumentRiskRatingIDProperty, .GetInt32(0))
          LoadProperty(RiskRatingProperty, .GetInt32(1))
          LoadProperty(DescriptionProperty, .GetString(2))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, InstrumentRiskRatingIDProperty)

      cm.Parameters.AddWithValue("@RiskRating", GetProperty(RiskRatingProperty))
      cm.Parameters.AddWithValue("@Description", GetProperty(DescriptionProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(InstrumentRiskRatingIDProperty, cm.Parameters("@InstrumentRiskRatingID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@InstrumentRiskRatingID", GetProperty(InstrumentRiskRatingIDProperty))
    End Sub

#End Region

  End Class

End Namespace