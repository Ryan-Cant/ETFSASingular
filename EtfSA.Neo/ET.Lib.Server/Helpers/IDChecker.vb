Imports ET.Api.Models.Enums

Public Class IDChecker

  Public Shared Function CheckIDNo(InvestorId As Integer, IDNo As String) As IDCheckResult

    If Misc.IDNumber.ValidIDNumber(IDNo, "") Then
      Dim AlreadyExists As Boolean = CommandProc.GetDataValue("CmdProcs.checkIDNoExists", {"@InvestorID", "@IDNo"}, {InvestorId, IDNo})
      If AlreadyExists Then
        Return IDCheckResult.IdAlreadyExists
      End If
    Else
      Return IDCheckResult.InvalidIDNumber
    End If

    Return IDCheckResult.Ok
  End Function

End Class