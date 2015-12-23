Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace GlobalAPI

  Public Class Contract

    ''' <summary>
    ''' This will create a contract for the investor. If 'investor_oid' is left blank the IDNo will be used to fetch it
    ''' </summary>
    ''' <param name="IDNo">SA ID number of the person</param>
    ''' <param name="investor_oid">Leave blank if unknown</param>
    ''' <param name="TaxFreeInd"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function PostContract(IDNo As String, investor_oid As String, TaxFreeInd As Boolean)

      Dim product_name As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).NormalInvestmentPlanName
      If TaxFreeInd Then
        product_name = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).TaxFreeSavingsPlanName
      End If
      If GetContracts(IDNo).Where(Function(f) f.product = product_name).FirstOrDefault IsNot Nothing Then
        Throw New Exception(String.Format("'{0}' already exists for person: {1}", product_name, IDNo))
      End If
      If String.IsNullOrEmpty(investor_oid) Then investor_oid = Person.GetInvestorOID(IDNo)

      Dim agency_name As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).AgencyName '"CIA!" '"87538717757028807" '"Peaceful Valley (PVC)"
      Dim ifa_name As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).IFAName '"IFA-123!" '86975767803606690
      Dim fee_split_name As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).FeeSplitName '"177329235327730624" '"Standard"
      Dim fee_structure_name As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).FeeStructureName '"Default Fee Structure"


      Dim contract As New Contract.Post_Contract(Now.Date, agency_name, ifa_name, investor_oid, fee_split_name, fee_structure_name, product_name)
      Dim InputJson = Singular.Web.Data.JSonWriter.SerialiseObject(contract, , False)
      Dim req = GlobalAPI.GetPostRequest(contract.GetMethod, InputJson)
      Dim result As String = ""
      Try
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, InputJson, result)
          End Using
        End Using
      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
        End Using
      End Try

      If Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).AutoApproveContract Then GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")

    End Function

    Private Shared Function GetContracts(IDNo As String) As List(Of Get_Contract)

      Dim list As New List(Of Get_Contract)
      Try
        Dim contractsLink As String = Person.GetRoles_Link(IDNo, "contracts")
        Dim req As System.Net.HttpWebRequest = GlobalAPI.GetGetRequest(contractsLink)
        Dim result As String = ""
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
          End Using
        End Using

        list = (From e In CType(System.Web.Helpers.Json.Decode(result).elements, System.Web.Helpers.DynamicJsonArray)
                Select New Get_Contract With {.number = e.number,
                                              .id = e.id.split(":")(3),
                                              .product = e.product}).ToList


      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
        End Using
      End Try
      Return list

    End Function

    Public Shared Function GetContract(IDNo As String, TaxFreeInd As Boolean) As Get_Contract

      Dim product_name As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).NormalInvestmentPlanName
      If TaxFreeInd Then
        product_name = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).TaxFreeSavingsPlanName
      End If
      Return GetContracts(IDNo).Where(Function(f) f.product = product_name).FirstOrDefault

    End Function

    Public Class Post_Contract

      Public Sub New(commencement_date As Date, agency_name As String, ifa_name As String, investor_oid As String, fee_split_name As String, fee_structure_name As String, product_name As String)
        Me.agency = New c_agency(agency_name)
        Me.commencement_date = commencement_date.ToString("yyyy-MM-dd")
        Me.ifa = New c_ifa(ifa_name)
        Me.investor = New c_investor(investor_oid)
        Me.fee_split = New c_fee_split(fee_split_name)
        Me.fee_structure_name = New c_fee_structure_name(fee_structure_name)
        Me.product = New c_product(product_name)
      End Sub

      Public Property media_type As String = "application/vnd.net.lautus.gls.contract.Contract+json"
      Public Property agency As c_agency
      Public Property commencement_date As String
      Public Property ifa As c_ifa
      Public Property investor As c_investor
      Public Property fee_split As c_fee_split
      Public Property fee_structure_name As c_fee_structure_name
      Public Property product As c_product

      Public Class c_agency
        Public Sub New(agency_name As String)
          Me.id = "urn:tau:natural:agency:" + agency_name
        End Sub

        Public Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
        Public Property id As String
      End Class

      Public Class c_ifa
        Public Sub New(ifa_name As String)
          Me.id = "urn:tau:natural:ifa:" + ifa_name
        End Sub

        Public Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
        Public Property id As String
      End Class

      Public Class c_investor
        Public Sub New(investor_oid As String)
          Me.id = "urn:tau:persistent:" + investor_oid + ":0"
        End Sub

        Public Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
        Public Property id As String
      End Class

      Public Class c_fee_split
        Public Sub New(fee_split_name As String)
          Me.id = "urn:tau:natural:fee_split:" + fee_split_name

          Me.id = String.Format("urn:tau:persistent:{0}:0", fee_split_name)

        End Sub

        Public Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
        Public Property id As String
      End Class

      Public Class c_fee_structure_name
        Public Sub New(fee_structure_name As String)
          Me.id = "urn:tau:natural:fee_structure_name:" + fee_structure_name
        End Sub

        Public Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
        Public Property id As String
      End Class

      Public Class c_product
        Public Sub New(product_name As String)
          Me.id = "urn:tau:natural:product:" + product_name
        End Sub

        Public Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
        Public Property id As String
      End Class

      Public Function GetMethod() As String
        Return "/rest/contracts"
      End Function

    End Class

    Public Class Get_Contract

      Public Property number As String
      Public Property id As String
      Public Property product As String

    End Class

  End Class

End Namespace