Imports System.ComponentModel
Namespace CallCentre

  Public Class TAUDebitOrder
    Public Property ContractNo As String
    Public Property SelfLink As String
    Public Property Amount As Decimal
    Public Property StartDate As DateTime

    Public ReadOnly Property DocumentName As String
      Get
        Return "DebitMandate_" + ContractNo + "_" + StartDate
      End Get

    End Property

  End Class

End Namespace
