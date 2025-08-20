
Imports ET.Lib.API.GlobalAPI.Contract
Imports ET.Lib.CallCentre
Imports ET.Lib.Investors
Imports ET.Lib.Investors.ReadOnly

Public Class InvestorEdit
  Inherits ETPageBase(Of InvestorsVM)

  Public Class InvestorsVM
    Inherits ETViewModel(Of InvestorsVM)

    Public Property InvestorCriteria As New InvestorList.Criteria()
    Public Property InvestorList As InvestorList
    Public Property SelectedInvestor As Investor

    Public Property DebitOrderList As New Dictionary(Of Integer, List(Of TAUDebitOrder))

    Public Shared TabIndexProperty As Csla.PropertyInfo(Of Integer) = RegisterSProperty(Of Integer)(Function(c) c.TabIndex)
    Public Property TabIndex As Integer
    Public Property HasConfirmedComChange As Boolean = False

    Public Property HasUserInactivityRole As Boolean

    Protected Overrides Sub Setup()
      MyBase.Setup()

      Dim InvestorID As Integer?

      If Page.Request.QueryString("id") IsNot Nothing Then
        InvestorID = Page.Request.QueryString("id")
      End If

      If InvestorID IsNot Nothing Then
        SelectedInvestor = InvestorList.GetInvestorList(InvestorID).First()
      End If

      HasUserInactivityRole = Singular.Security.HasAccess("Call Centre Admin.User Inactivity")

      ClientDataProvider.AddDataSource(Of ET.Lib.Maintenance.PortfolioTypeList)(Singular.DataAnnotations.DropDownWeb.SourceType.CommonData)
      ClientDataProvider.AddDataSource(Of ET.Lib.Maintenance.InvestorTypeList)(Singular.DataAnnotations.DropDownWeb.SourceType.CommonData)
      ClientDataProvider.AddDataSource(Of ET.Lib.CommonData.Enums.InvestorFICAStatus)(Singular.DataAnnotations.DropDownWeb.SourceType.None)
      ClientDataProvider.AddDataSource(Of ET.Lib.Maintenance.ROProvinceList)(Singular.DataAnnotations.DropDownWeb.SourceType.CommonData)
      ClientDataProvider.AddDataSource(Of ET.Lib.CommonData.Enums.InvestorStatus)(Singular.DataAnnotations.DropDownWeb.SourceType.None)
      ClientDataProvider.AddDataSource(Of ET.Api.Models.Enums.IDType)(Singular.DataAnnotations.DropDownWeb.SourceType.None)

    End Sub

    <Singular.Web.WebCallable()>
    Public Shared Function FindInvestor(IDNo As String, FirstName As String, Surname As String, CellNo As String, Email As String) As InvestorList
      Return InvestorList.GetInvestorList(IDNo, FirstName, Surname, CellNo, Email)
    End Function

    <Singular.Web.WebCallable()>
    Public Shared Function ViewInvestor(InvestorID As Integer) As Investor
      Return InvestorList.GetInvestorList(InvestorID).First()
    End Function

    <Singular.Web.WebCallable()>
    Public Shared Function SaveInvestor(SelectedInvestor As Investor)
      Return SelectedInvestor.TrySave(GetType(InvestorList))
    End Function

    <Singular.Web.WebCallable>
    Public Shared Function FetchContributions(InvestorID As Integer, ROPortfolioList As List(Of ROPortfolio))
      Try
        For Each p As ROPortfolio In ROPortfolioList
          Dim ic As Tuple(Of Decimal, Decimal) = ET.Lib.Integration.InvestorIntegration.GetInvestorContributions(InvestorID, p.PortfolioTypeID)
          p.SetContributions(ic.Item1, ic.Item2)
        Next
        Return ROPortfolioList
      Catch ex As Exception
        Return New Singular.Web.Result(False, "Error fetching contributions")
      End Try
    End Function

    <Singular.Web.WebCallable>
    Public Shared Function FetchDebitOrderMandates(InvestorID As Integer, ROPortfolioList As List(Of ROPortfolio))
      Try
        Dim DebitOrderList As New List(Of TAUDebitOrder)
        Dim Investor = ET.Lib.Investors.Investor.GetInvestor(InvestorID, False)

        For Each Portfolio In ROPortfolioList
          Dim Contracts = GetContractSummary(Investor.IDNo, Portfolio.PortfolioTypeID)

          If Contracts IsNot Nothing Then
            For Each Debit In ET.Lib.Integration.InvestorIntegration.GetDebitOrdertList(Contracts.number)
              DebitOrderList.Add(New TAUDebitOrder() With {
                .StartDate = Debit.StartDate,
                .SelfLink = Debit.SelfLink,
                .Amount = Debit.Amount,
                .ContractNo = Debit.ContractNo
              })
            Next
          End If
        Next

        Return DebitOrderList
      Catch ex As Exception
        Return New Singular.Web.Result(False, "Error fetching debit orders")
      End Try
    End Function

    <Singular.Web.WebCallable>
    Public Shared Function DownloadDebitOrderMandate(ContractNo As String, SelfLink As String, IDNo As String)
      Dim rpt As New ET.Reports.InvestorReports.DebitOrderMandate(ContractNo, SelfLink, IDNo)

      Dim docType = rpt.GetDocumentFile(Singular.Reporting.ReportDocumentType.PDF)

      Return New Singular.Documents.Document(docType.FileName, docType.FileBytes)

    End Function
  End Class
End Class