' Generated 01 Mar 2016 14:28 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Trades

  <Serializable()> _
  Public Class RecurringTradeRequestDetailList
    Inherits SingularBusinessListBase(Of RecurringTradeRequestDetailList, RecurringTradeRequestDetail)

#Region " Business Methods "

    Public Function GetItem(RecurringTradeRequestDetailID As Integer) As RecurringTradeRequestDetail

      For Each child As RecurringTradeRequestDetail In Me
        If child.RecurringTradeRequestDetailID = RecurringTradeRequestDetailID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Recurring Trade Request Details"

    End Function

    Public Sub MarkAllNew()

      For Each parent As RecurringTradeRequestDetail In Me
        parent.MarkAsNew()
      Next

    End Sub


#End Region

#Region " Data Access "

    Public Shared Function NewRecurringTradeRequestDetailList() As RecurringTradeRequestDetailList

      Return New RecurringTradeRequestDetailList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

#End Region

  End Class

End Namespace