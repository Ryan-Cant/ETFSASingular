' Generated 14 Apr 2016 18:38 - Singular Systems Object Generator Version 2.2.677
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
  Public Class ROAllowedCommunicationPreferenceTypeList
    Inherits CSReadOnlyListBase(Of ROAllowedCommunicationPreferenceTypeList, ROAllowedCommunicationPreferenceType)

#Region " Parent "

    <NotUndoable()> Private mParent As CommunicationType
#End Region

#Region " Business Methods "

    Public Function GetItem(AllowedCommunicationPreferenceTypeID As Integer) As ROAllowedCommunicationPreferenceType

      For Each child As ROAllowedCommunicationPreferenceType In Me
        If child.AllowedCommunicationPreferenceTypeID = AllowedCommunicationPreferenceTypeID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Allowed Communication Preference Types"

    End Function

#End Region

#Region " Data Access "

    Public Shared Function NewROAllowedCommunicationPreferenceTypeList() As ROAllowedCommunicationPreferenceTypeList

      Return New ROAllowedCommunicationPreferenceTypeList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

#End Region

  End Class

End Namespace