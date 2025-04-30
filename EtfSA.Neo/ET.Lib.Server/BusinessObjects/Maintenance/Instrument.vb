' Generated 17 Dec 2015 10:04 - Singular Systems Object Generator Version 2.2.677
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Maintenance

  <Serializable()>
  Public Class Instrument
    Inherits ETBusinessBase(Of Instrument)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared InstrumentIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InstrumentID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property InstrumentID() As Integer
      Get
        Return GetProperty(InstrumentIDProperty)
      End Get
    End Property

    Public Shared InstrumentCodeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.InstrumentCode, "Instrument Code", "")
    ''' <summary>
    ''' Gets and sets the Instrument Code value
    ''' </summary>
    <Display(Name:="Instrument Code", Description:="Code used to Uniquely identify an Instrument"),
    Required(ErrorMessage:="Instrument Code required"),
    StringLength(12, ErrorMessage:="Instrument Code cannot be more than 12 characters")>
    Public Property InstrumentCode() As String
      Get
        Return GetProperty(InstrumentCodeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(InstrumentCodeProperty, Value)
      End Set
    End Property

    Public Shared InstrumentNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.InstrumentName, "Instrument", "")
    ''' <summary>
    ''' Gets and sets the Instrument Name value
    ''' </summary>
    <Display(Name:="Instrument", Description:="Instrument name. "),
    Required(ErrorMessage:="Instrument required"),
    StringLength(50, ErrorMessage:="Instrument cannot be more than 50 characters")>
    Public Property InstrumentName() As String
      Get
        Return GetProperty(InstrumentNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(InstrumentNameProperty, Value)
      End Set
    End Property

    Public Shared BuyPriceProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.BuyPrice, "Buy Price", CDec(0))
    ''' <summary>
    ''' Gets and sets the Buy Price value
    ''' </summary>
    <Display(Name:="Buy Price", Description:="", AutoGenerateField:=False)>
    Public Property BuyPrice() As Decimal
      Get
        Return GetProperty(BuyPriceProperty)
      End Get
      Set(ByVal Value As Decimal)
        SetProperty(BuyPriceProperty, Value)
      End Set
    End Property

    Public Shared SellPriceProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.SellPrice, "Sell Price", CDec(0))
    ''' <summary>
    ''' Gets and sets the Sell Price value
    ''' </summary>
    <Display(Name:="Sell Price", Description:="", AutoGenerateField:=False)>
    Public Property SellPrice() As Decimal
      Get
        Return GetProperty(SellPriceProperty)
      End Get
      Set(ByVal Value As Decimal)
        SetProperty(SellPriceProperty, Value)
      End Set
    End Property

    Public Shared MoneyMarketIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.MoneyMarketInd, "Money Market", False)
    ''' <summary>
    ''' Gets and sets the Old value
    ''' </summary>
    <Display(Name:="Money Market", Description:="Identifies an Instrument as the Money Market instument that will be used to hold cash."),
    Required(ErrorMessage:="Money Market required")>
    Public Property MoneyMarketInd() As Boolean
      Get
        Return GetProperty(MoneyMarketIndProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(MoneyMarketIndProperty, Value)
      End Set
    End Property

    Public Shared CashIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.CashInd, "Cash", False)
    ''' <summary>
    ''' Gets the Cash value
    ''' </summary>
    <Display(Name:="Cash", Description:="Indicates that this Instrument is a cash holding instrument.")>
    Public Property CashInd() As Boolean
      Get
        Return GetProperty(CashIndProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(MoneyMarketIndProperty, Value)
      End Set
    End Property

    Public Shared OldIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.OldInd, "Old", False)
    ''' <summary>
    ''' Gets and sets the Old value
    ''' </summary>
    <Display(Name:="Old", Description:="Used to mark instruments that are no longer available."),
    Required(ErrorMessage:="Old required")>
    Public Property OldInd() As Boolean
      Get
        Return GetProperty(OldIndProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(OldIndProperty, Value)
      End Set
    End Property

    Public Shared IsTradeableProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.IsTradeable, "Is Tradeable?", True)
    ''' <summary>
    ''' Gets and sets the IsTradeable value
    ''' </summary>
    Public Property IsTradeable() As Boolean
      Get
        Return GetProperty(IsTradeableProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(IsTradeableProperty, Value)
      End Set
    End Property

    Public Shared InstrumentDescriptionProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.InstrumentDescription, "Instrument Description", "")
    ''' <summary>
    ''' Gets and Sets Instrument Description
    ''' </summary>
    <Display(Name:="Instrument Description", Description:="Description of the Instrument")>
    Public Property InstrumentDescription() As String
      Get
        Return GetProperty(InstrumentDescriptionProperty)
      End Get
      Set(value As String)
        SetProperty(InstrumentDescriptionProperty, value)
      End Set
    End Property

    Public Shared InstrumentRiskRatingIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InstrumentRiskRatingID, "Risk Rating", Nothing)
    ''' <summary>
    ''' Gets and sets the Call Type value
    ''' </summary>
    <Display(Name:="Risk Rating", Description:="The risk rating of the Instrument."),
     Singular.DataAnnotations.DropDownWeb(GetType(Maintenance.ROInstrumentRiskRatingList), ValueMember:="InstrumentRiskRatingID")>
    Public Property InstrumentRiskRatingID() As Integer?
      Get
        Return GetProperty(InstrumentRiskRatingIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(InstrumentRiskRatingIDProperty, Value)
      End Set
    End Property

    Public Shared HasTradeCostsProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.HasTradeCosts, "Has Trade Costs", True)
    ''' <summary>
    ''' Gets and sets the Has Trade Costs indicator
    ''' </summary>
    <Display(Name:="Has Trade Costs?", Description:="Used to mark instruments that do not attract trade costs."),
    Required(ErrorMessage:="Has Trade Costs is required")>
    Public Property HasTradeCosts() As Boolean
      Get
        Return GetProperty(HasTradeCostsProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(HasTradeCostsProperty, Value)
      End Set
    End Property

    Public Shared SmallImageProperty As PropertyInfo(Of Singular.Documents.TemporaryDocumentNotRequired) = RegisterProperty(Of Singular.Documents.TemporaryDocumentNotRequired)(Function(c) c.SmallImage)
    <Singular.DataAnnotations.ObjectProperty(True), Singular.DataAnnotations.FileInput(AllowOverwrite:=True)>
    Public Property SmallImage As Singular.Documents.TemporaryDocumentNotRequired
      Get
        If GetProperty(SmallImageProperty) Is Nothing Then
          SmallImage = New Singular.Documents.TemporaryDocumentNotRequired
        End If
        Return GetProperty(SmallImageProperty)
      End Get
      Set(value As Singular.Documents.TemporaryDocumentNotRequired)
        SetProperty(SmallImageProperty, value)
      End Set
    End Property

    Public Shared LargeImageProperty As PropertyInfo(Of Singular.Documents.TemporaryDocumentNotRequired) = RegisterProperty(Of Singular.Documents.TemporaryDocumentNotRequired)(Function(c) c.LargeImage)
    <Singular.DataAnnotations.ObjectProperty(True), Singular.DataAnnotations.FileInput(AllowOverwrite:=True)>
    Public Property LargeImage As Singular.Documents.TemporaryDocumentNotRequired
      Get
        If GetProperty(LargeImageProperty) Is Nothing Then
          LargeImage = New Singular.Documents.TemporaryDocumentNotRequired
        End If
        Return GetProperty(LargeImageProperty)
      End Get
      Set(value As Singular.Documents.TemporaryDocumentNotRequired)
        SetProperty(LargeImageProperty, value)
      End Set
    End Property

    Public Shared SmallImageIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.SmallImageID)
    ''' <summary>
    ''' Gets the SmallImage Document ID
    ''' </summary>
    <Browsable(False)>
    Public ReadOnly Property SmallImageID() As Integer?
      Get
        If Not SmallImage Is Nothing Then
          Return SmallImage.DocumentID
        End If
      End Get
    End Property

    Public Shared LargeImageIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.LargeImageID)
    ''' <summary>
    ''' Gets the LargeImage Document ID
    ''' </summary> 
    <Browsable(False)>
    Public ReadOnly Property LargeImageID() As Integer?
      Get
        If Not LargeImage Is Nothing Then
          Return LargeImage.DocumentID
        End If
      End Get
    End Property

    Public Shared InstrumentProviderIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InstrumentProviderID, "Instrument Provider", defaultValue:=Nothing)
    ''' <summary>
    ''' Gets and sets the Call Type value
    ''' </summary>
    <Display(Name:="Instrument Provider"),
     Singular.DataAnnotations.DropDownWeb(GetType(Maintenance.ROInstrumentProviderList), ValueMember:="InstrumentProviderID")>
    Public Property InstrumentProviderID() As Integer?
      Get
        Return GetProperty(InstrumentProviderIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(InstrumentProviderIDProperty, Value)
      End Set
    End Property

    Public Shared RegionIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.RegionID, "Region", defaultValue:=Nothing)
    ''' <summary>
    ''' Gets and sets the Call Type value
    ''' </summary>
    <Display(Name:="Region"),
     Singular.DataAnnotations.DropDownWeb(GetType(Maintenance.RORegionList), ValueMember:="RegionID")>
    Public Property RegionID() As Integer?
      Get
        Return GetProperty(RegionIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(RegionIDProperty, Value)
      End Set
    End Property

    Public Shared AssetClassIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.AssetClassID, "Asset Class", defaultValue:=Nothing)
    ''' <summary>
    ''' Gets and sets the Call Type value
    ''' </summary>
    <Display(Name:="Asset Class"),
     Singular.DataAnnotations.DropDownWeb(GetType(Maintenance.ROAssetClassList), ValueMember:="AssetClassID")>
    Public Property AssetClassID() As Integer?
      Get
        Return GetProperty(AssetClassIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(AssetClassIDProperty, Value)
      End Set
    End Property

    Public Shared StrategyIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.StrategyID, "Strategy", defaultValue:=Nothing)
    ''' <summary>
    ''' Gets and sets the Strategy name
    ''' </summary>
    <Display(Name:="Strategy"),
     Singular.DataAnnotations.DropDownWeb(GetType(Maintenance.ROStrategyList), ValueMember:="StrategyID")>
    Public Property StrategyID() As Integer?
      Get
        Return GetProperty(StrategyIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(StrategyIDProperty, Value)
      End Set
    End Property

    Public Shared TotalExpenseRatioProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.TotalExpenseRatio, "Total Expense Ratio", CDec(0))
    ''' <summary>
    ''' Gets and sets the total expense ratio
    ''' </summary>
    <Display(Name:="Total Expense Ratio", Description:="")>
    Public Property TotalExpenseRatio() As Decimal
      Get
        Return GetProperty(TotalExpenseRatioProperty)
      End Get
      Set(ByVal Value As Decimal)
        SetProperty(TotalExpenseRatioProperty, Value)
      End Set
    End Property

    Public Shared ISINProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.ISIN, "ISIN", "")
    ''' <summary>
    ''' Gets and sets the ISIN code
    ''' </summary>
    <Display(Name:="ISIN", Description:="ISIN code.")>
    Public Property ISIN() As String
      Get
        Return GetProperty(ISINProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(ISINProperty, Value)
      End Set
    End Property

    Public Shared InstrumentTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InstrumentTypeID, "Instrument Type", Nothing)
    ''' <summary>
    ''' Gets and sets instrument type ID
    ''' </summary>
    <Display(Name:="Instrument Type", Description:="The Type of Instrument."),
     Singular.DataAnnotations.DropDownWeb(GetType(Maintenance.ROInstrumentTypeList), ValueMember:="InstrumentTypeID")>
    Public Property InstrumentTypeID() As Integer?
      Get
        Return GetProperty(InstrumentTypeIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(InstrumentTypeIDProperty, Value)
      End Set
    End Property

    Public Shared IncomeTreatmentIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.IncomeTreatmentID, "Income Treatment ID", Nothing)
    ''' <summary>
    ''' Gets and sets Instrument Income Treatment ID
    ''' </summary>
    <Display(Name:="Income Treatment", Description:="The Instrument Income Treatment."),
     Singular.DataAnnotations.DropDownWeb(GetType(Maintenance.ROIncomeTreatmentList), ValueMember:="IncomeTreatmentID")>
    Public Property IncomeTreatmentID() As Integer?
      Get
        Return GetProperty(IncomeTreatmentIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(IncomeTreatmentIDProperty, Value)
      End Set
    End Property

    Public Shared InvestableTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestableTypeID, "Investable Type", 1)
    ''' <summary>
    ''' Gets and Sets the investable Type
    ''' </summary>
    <Display(Name:="Investable Type"),
    Singular.DataAnnotations.DropDownWeb(GetType(Maintenance.InvestableTypeList), ValueMember:="InvestableTypeID")>
    Public Property InvestableTypeID() As Integer
      Get
        Return GetProperty(InvestableTypeIDProperty)
      End Get
      Set(ByVal Value As Integer)
        SetProperty(InvestableTypeIDProperty, Value)
      End Set
    End Property

    Public Shared InvestableTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.InvestableType, "Investable Type", "")
    ''' <summary>
    ''' Gets the String Value for the Investable type 
    ''' </summary>
    <Browsable(False)>
    Public ReadOnly Property InvestableType As String
      Get
        If InvestableTypeID = CommonData.Enums.InvestableType.Instrument Then
          Return "Instrument"
        ElseIf InvestableTypeID = CommonData.Enums.InvestableType.ModelPortfolio Then
          Return "Model Portfolio"
        Else
          Return ""
        End If
      End Get
    End Property

    Public Shared IncomeTreatmentDescriptionProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.IncomeTreatmentDescription, "Income Treatment Description", "")
    ''' <summary>
    ''' Gets the String Value for the Income Treatment  
    ''' </summary>
    <Browsable(False)>
    Public ReadOnly Property IncomeTreatmentDescription As String
      Get
        If IncomeTreatmentID <> 0 Then
          Return CommonData.Lists.ROIncomeTreatmentList.GetItem(IncomeTreatmentID).IncomeTreatment
        Else
          Return ""
        End If
      End Get
    End Property

    Public Shared MinimumInvestmentAmountProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.MinimumInvestmentAmount, "Minimum Investment Amount", 300)
    ''' <summary>
    ''' Gets and sets the Minimum Investment Amount value
    ''' </summary>
    <Display(Name:="Minimum Investment Amount", Description:="This is the minimum investment amount required when investors want to purchase the instrument")>
    Public Property MinimumInvestmentAmount() As Decimal
      Get
        Return GetProperty(MinimumInvestmentAmountProperty)
      End Get
      Set(ByVal Value As Decimal)
        SetProperty(MinimumInvestmentAmountProperty, Value)
      End Set
    End Property

    Public Shared DeletedByProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.DeletedBy)
    ''' <summary>
    ''' Gets and sets the Deleted By value
    ''' </summary>
    Public Property DeletedBy() As Integer?
      Get
        Return GetProperty(DeletedByProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(DeletedByProperty, Value)
      End Set
    End Property

    Public Shared DeletedOnProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.DeletedOn)
    ''' <summary>
    ''' Gets and sets the Deleted On value
    ''' </summary>
    Public Property DeletedOn As DateTime?
      Get
        Return GetProperty(DeletedOnProperty)
      End Get
      Set(ByVal Value As DateTime?)
        SetProperty(DeletedOnProperty, Value)
      End Set
    End Property

    Public Shared UnderlyingInstrumentsCountProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.UnderlyingInstrumentsCount, "Underlying Instruments Count")
    ''' <summary>
    ''' Gets the Underlying Instruments Count value, this is the number of instruments linked to a Model Portfolio
    ''' </summary>
    Public ReadOnly Property UnderlyingInstrumentsCount() As Integer
      Get
        Return GetProperty(UnderlyingInstrumentsCountProperty)
      End Get
    End Property

    Public Function GetAPINode() As String

      Return CommonData.Lists.InvestableTypeList.GetItem(InvestableTypeID).InvestableType.ToLower()

    End Function

    Public Function GetAPINodeValue() As String

      Return IIf(InvestableTypeID = CommonData.Enums.InvestableType.Instrument, InstrumentCode, InstrumentName)

    End Function


#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InstrumentIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.InstrumentName.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Instrument")
        Else
          Return String.Format("Blank {0}", "Instrument")
        End If
      Else
        Return Me.InstrumentName
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()
      Me.BusinessRules.AddRule(New Singular.Rules.UniqueInCachedList(Of InstrumentList, Instrument)({InstrumentCodeProperty}))
      Me.BusinessRules.AddRule(New Singular.Rules.UniqueInCachedList(Of InstrumentList, Instrument)({InstrumentNameProperty}))
      With AddWebRule(InstrumentCodeProperty)  'checks Instrument Code Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].InstrumentCode().toLowerCase().trim() == Value.toLowerCase().trim()) {" & vbCrLf &
                              "    CtlError.AddError('Instrument Code must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With



      With AddWebRule(InstrumentNameProperty)  'checks Instrument Code Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].InstrumentName().toLowerCase().trim() == Value.toLowerCase().trim()) {" & vbCrLf &
                              "    CtlError.AddError('Instrument must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With



    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewInstrument() method.

    End Sub

    Public Shared Function NewInstrument() As Instrument

      Return DataPortal.CreateChild(Of Instrument)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetInstrument(dr As SafeDataReader) As Instrument

      Dim i As New Instrument()
      i.Fetch(dr)
      Return i

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(InstrumentIDProperty, .GetInt32(0))
          LoadProperty(InstrumentCodeProperty, .GetString(1))
          LoadProperty(InstrumentNameProperty, .GetString(2))
          LoadProperty(MoneyMarketIndProperty, .GetBoolean(3))
          LoadProperty(CashIndProperty, .GetBoolean(4))
          LoadProperty(OldIndProperty, .GetBoolean(5))
          LoadProperty(InstrumentDescriptionProperty, .GetString(6))
          LoadProperty(InstrumentRiskRatingIDProperty, .GetInt32(7))
          LoadProperty(BuyPriceProperty, .GetDecimal(8))
          LoadProperty(SellPriceProperty, .GetDecimal(9))
          LoadProperty(HasTradeCostsProperty, .GetBoolean(10))
          LoadProperty(SmallImageProperty, New Singular.Documents.TemporaryDocumentNotRequired)
          If .GetValue(11) IsNot Nothing Then
            SmallImage.SetDocument(.GetInt32(11), .GetString(12))
          End If
          LoadProperty(LargeImageProperty, New Singular.Documents.TemporaryDocumentNotRequired)
          If .GetValue(13) IsNot Nothing Then
            LargeImage.SetDocument(.GetInt32(13), .GetString(14))
          End If
          LoadProperty(InstrumentProviderIDProperty, .GetInt32(15))
          LoadProperty(RegionIDProperty, .GetInt32(16))
          LoadProperty(AssetClassIDProperty, .GetInt32(17))
          LoadProperty(StrategyIDProperty, .GetInt32(18))
          LoadProperty(TotalExpenseRatioProperty, .GetDecimal(19))
          LoadProperty(ISINProperty, .GetString(20))
          LoadProperty(InstrumentTypeIDProperty, .GetInt32(21))
          LoadProperty(IncomeTreatmentIDProperty, .GetInt32(22))
          LoadProperty(InvestableTypeIDProperty, .GetInt32(23))
          LoadProperty(IsTradeableProperty, .GetBoolean(24))
          LoadProperty(MinimumInvestmentAmountProperty, .GetDecimal(25))
          LoadProperty(UnderlyingInstrumentsCountProperty, .GetInt32(26))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, InstrumentIDProperty)

      cm.Parameters.AddWithValue("@InstrumentCode", GetProperty(InstrumentCodeProperty))
      cm.Parameters.AddWithValue("@Instrument", GetProperty(InstrumentNameProperty))
      cm.Parameters.AddWithValue("@MoneyMarketInd", GetProperty(MoneyMarketIndProperty))
      cm.Parameters.AddWithValue("@CashInd", GetProperty(CashIndProperty))
      cm.Parameters.AddWithValue("@OldInd", GetProperty(OldIndProperty))
      cm.Parameters.AddWithValue("@InstrumentDescription", GetProperty(InstrumentDescriptionProperty))
      cm.Parameters.AddWithValue("@InstrumentRiskRatingID", GetProperty(InstrumentRiskRatingIDProperty))
      cm.Parameters.AddWithValue("@BuyPrice", GetProperty(BuyPriceProperty))
      cm.Parameters.AddWithValue("@SellPrice", GetProperty(SellPriceProperty))
      cm.Parameters.AddWithValue("@HasTradeCosts", GetProperty(HasTradeCostsProperty))
      cm.Parameters.AddWithValue("@SmallImageID", SmallImage.DocumentID)
      cm.Parameters.AddWithValue("@LargeImageID", LargeImage.DocumentID)
      cm.Parameters.AddWithValue("@InstrumentProviderID", Singular.Misc.ZeroNothing(GetProperty(InstrumentProviderIDProperty)))
      cm.Parameters.AddWithValue("@RegionID", Singular.Misc.ZeroNothing(GetProperty(RegionIDProperty)))
      cm.Parameters.AddWithValue("@AssetClassID", Singular.Misc.ZeroNothing(GetProperty(AssetClassIDProperty)))
      cm.Parameters.AddWithValue("@StrategyID", Singular.Misc.ZeroNothing(GetProperty(StrategyIDProperty)))
      cm.Parameters.AddWithValue("@TotalExpenseRatio", GetProperty(TotalExpenseRatioProperty))
      cm.Parameters.AddWithValue("@ISIN", GetProperty(ISINProperty))
      cm.Parameters.AddWithValue("@InstrumentTypeID", Singular.Misc.ZeroNothing(GetProperty(InstrumentTypeIDProperty)))
      cm.Parameters.AddWithValue("@IncomeTreatmentID", Singular.Misc.ZeroNothing(GetProperty(IncomeTreatmentIDProperty)))
      cm.Parameters.AddWithValue("@InvestableTypeID", GetProperty(InvestableTypeIDProperty))
      cm.Parameters.AddWithValue("@IsTradeable", GetProperty(IsTradeableProperty))
      cm.Parameters.AddWithValue("@MinimumInvestmentAmount", GetProperty(MinimumInvestmentAmountProperty))
      cm.Parameters.AddWithValue("@DeletedBy", Singular.Misc.NothingDBNull(GetProperty(DeletedByProperty)))
      cm.Parameters.AddWithValue("@DeletedOn", Singular.Misc.NothingDBNull(DeletedOn))


      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(InstrumentIDProperty, cm.Parameters("@InstrumentID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@InstrumentID", GetProperty(InstrumentIDProperty))
    End Sub

#End Region

  End Class

End Namespace