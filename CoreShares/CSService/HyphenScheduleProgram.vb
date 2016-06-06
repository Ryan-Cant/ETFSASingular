Imports CSLib.HyphenVerification

Public Class HyphenScheduleProgram
  Inherits Singular.Service.ScheduleProgramBase

  Public Sub New()
    MyBase.New(5, "Hyphen Program")
  End Sub

  Protected Overrides Function StartSchedule() As Boolean
    WriteProgress("Hyphen Service Started")
    Return True
  End Function

  Protected Overrides Function StopSchedule() As Boolean
    WriteProgress("Hyphen Service Stopped")
    Return True
  End Function

  Protected Overrides Sub TimeUp()

    Dim listSubmit As HyphenVerificationList = HyphenVerificationList.GetHyphenVerificationList(False, Nothing)
    Dim listResponse As HyphenVerificationList = HyphenVerificationList.GetHyphenVerificationList(True, False)
    Dim obj As Singular.SaveHelper
    If listSubmit.Count > 0 Then
      WriteProgress(String.Format("Found {0} bank details to submit", listSubmit.Count))
      Try
        listSubmit.Verify()
      Catch ex As Exception
        WriteProgress(String.Format("Error during bank details query: {0}", Singular.Debug.RecurseExceptionMessage(ex)))
      Finally
        obj = listSubmit.TrySave
      End Try
      listSubmit = obj.SavedObject
      If obj.Success Then
        WriteProgress(String.Format("{0} bank details to submitted for verification", listSubmit.Where(Function(f) f.RequestSentDateTime.HasValue).Count))
      Else
        WriteProgress(String.Format("Error submitting: {0}", obj.ErrorText))
      End If
    End If

    If listResponse.Count > 0 Then
      WriteProgress(String.Format("Found {0} bank details to query", listResponse.Count))
      Try
        listResponse.Query()
      Catch ex As Exception
        WriteProgress(String.Format("Error during bank details query: {0}", Singular.Debug.RecurseExceptionMessage(ex)))
      Finally
        obj = listResponse.TrySave
      End Try
      listResponse = obj.SavedObject
      If obj.Success Then
        WriteProgress(String.Format("{0} bank details' status queried", listResponse.Where(Function(f) f.ResponseDateTime.HasValue).Count))
      Else
        WriteProgress(String.Format("Error querying: {0}", obj.ErrorText))
      End If
    End If

  End Sub

End Class
