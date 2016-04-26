' Generated 23 Jul 2014 13:06 - Singular Systems Object Generator Version 2.1.661
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace CallCentre.Documents

  <Serializable()> _
  Public Class RODocumentList
    Inherits SingularBusinessListBase(Of RODocumentList, RODocument)

#Region "  Parent  "

    <NotUndoable()> Private mParent As ROInvestor
#End Region

#Region "  Business Methods  "

    Public Function GetItem(InvestorDocumentID As Integer) As RODocument

      For Each child As RODocument In Me
        If child.InvestorDocumentID = InvestorDocumentID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "s"

    End Function

#End Region

#Region "  Data Access  "

#Region "  Common  "

    Public Shared Function NewRODocumentList() As RODocumentList

      Return New RODocumentList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

#End Region

#Region "  Silverlight  "

#If SILVERLIGHT Then

#End Region

#Region " .NET Data Access "

#Else

#End Region

#Region "  .Net Data Access  "

#End If

#End Region

#End Region

  End Class

End Namespace