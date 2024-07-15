Imports ET.Lib.API.GlobalAPI.Base
Imports ET.Lib.API.GlobalAPI.Models.Common
Imports ET.Lib.API.GlobalAPI.Models.ModelPortfolio
Imports Link = ET.Lib.API.GlobalAPI.Models.Common.Link
Imports Unit = ET.Lib.API.GlobalAPI.Models.Common.Unit

Namespace API.GlobalAPI.Models

  Public Class Contribution
    Inherits GlobalAPIModelBase

    Public Overrides Property media_type As String
    Public Property elements As List(Of ContributionElement)

    Public Overloads Shared Function GetMethod(ContractNo As String) As String
      Return $"/rest/contracts/urn:tau:natural:contract:{ContractNo}/recurring_contributions"
    End Function

    Public Shared Function GetActiveContribution(ContractNo As String) As ContributionElement
      Dim result As String = GlobalAPI.GetResponseStreamResult(GetMethod(ContractNo), HttpWebRequestType.GET)

      If Not String.IsNullOrEmpty(result) Then
        Dim contribution = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Contribution)(result)
        Return contribution.elements.FirstOrDefault(Function(c) IsNothing(c.end_date))
      End If

      Return Nothing

    End Function

    Public Shared Function GetInstrument(Text As String) As Maintenance.Instrument
      Dim startIndex As Integer = Text.IndexOf("(") + 1
      Dim endIndex As Integer = Text.IndexOf(")", startIndex)

      If startIndex > 0 AndAlso endIndex > startIndex Then
        Dim InstrumentCode = Text.Substring(startIndex, endIndex - startIndex)
        Return CommonData.Lists.InstrumentList.GetItemByInstrumentCode(InstrumentCode)
      End If

      Return Nothing
    End Function

  End Class

  Public Class ContributionElement
    Public Property id As String
    Public Property links As List(Of Link)
    Public Property ref_id As Object
    Public Property contribution_day As String
    Public Property end_date As String
    Public Property frequency As Frequency
    Public Property investable_choice As InvestableChoice
    Public Property next_collection_amount As NextCollectionAmount
    Public Property next_collection_date As String
    Public Property start_date As String
    Public Property bank_account As BankAccount
    Public Property last_processed_date As String

  End Class

  Public Class Initial_Contribution
    Public Property media_type As String
    Public Property number As String
    Public Property unit As Unit
  End Class

  Public Class InvestableChoice
    Public Property media_type As String
    Public Property investable_selections As InvestableSelections
    Public Property locked As Boolean
  End Class

  Public Class InvestableSelections
    Public Property media_type As String
    Public Property elements As List(Of Element)
    Public Property links As Object
    Public Property total As Integer

    Class Element
      Public Property media_type As String
      Public Property investable As Investable
      Public Property percentage_allocation As Percentage_Allocation
    End Class

  End Class

  Public Class NextCollectionAmount
    Public Property media_type As String
    Public Property number As String
    Public Property unit As Unit
  End Class

End Namespace