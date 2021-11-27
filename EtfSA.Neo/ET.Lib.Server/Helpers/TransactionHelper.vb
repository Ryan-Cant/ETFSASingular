Public Class TransactionHelper
  Inherits ETBusinessBase(Of TransactionHelper)

  Public Shared Sub PerformUnitOfWork(Callback As Action)
    Dim Helper = New TransactionHelper()
    Helper.DoUnitOfWork(Callback)
  End Sub
End Class
