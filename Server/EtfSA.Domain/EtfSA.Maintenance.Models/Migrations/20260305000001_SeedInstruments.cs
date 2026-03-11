using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace EtfSA.Maintenance.Models.Migrations
{
    [DbContext(typeof(MaintenanceDbContext))]
    [Migration("20260305000001_SeedInstruments")]
    /// <inheritdoc />
    public partial class SeedInstruments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [Instruments])
BEGIN
  SET IDENTITY_INSERT [Instruments] ON;
  INSERT INTO [Instruments] ([InstrumentId],[InstrumentCode],[InstrumentName],[MoneyMarketInd],[IsActive],[AssetClassId],[InstrumentTypeId],[InstrumentProviderId],[InvestableTypeId],[BuyPrice],[SellPrice],[ModifiedBy],[ModifiedOn]) VALUES
  (1,'CTOP50','Coreshares Top 50',0,1,3,1,5,2,22.0700,22.0700,0,'2026-03-05'),
  (2,'DIVTRX','CoreShares S&P South Africa Dividend Aristocrats Index',0,1,3,1,5,1,18.8300,18.8300,0,'2026-03-05'),
  (3,'LVLTRX','CoreShares LowVolTrax',0,0,4,NULL,5,1,0.0000,0.0000,0,'2026-03-05'),
  (4,'PREFTX','CoreShares PrefTrax',0,1,2,1,5,1,6.9200,6.9200,0,'2026-03-05'),
  (7,'HPMMF','Hollard Prime Money Market Fund B',0,1,NULL,NULL,11,1,1.0000,1.0000,0,'2026-03-05'),
  (9,'SMART','CoreShares SciBeta M-FI',0,1,3,1,5,1,37.8300,37.8300,0,'2026-03-05'),
  (10,'GLPROP','CoreShares S&P Global Property 40 Index',0,1,6,1,5,1,0.0000,0.0000,0,'2026-03-05'),
  (11,'CSP500','Coreshares S&P 500',0,1,3,1,5,2,0.0000,0.0000,0,'2026-03-05'),
  (12,'GLODIV','CoreShares S&P Global Dividend Aristocrats Index',0,1,3,1,5,1,14.4200,14.4200,0,'2026-03-05'),
  (13,'CSTIA','CoreShares Stable Income Fund A',0,1,5,NULL,5,1,0.9273,0.9273,0,'2026-03-05'),
  (14,'CSWACA','CoreShares Wealth Accumulation Fund A',0,1,5,NULL,5,1,0.9608,0.9608,0,'2026-03-05'),
  (15,'CSPROP','CoreShares SA Property Income',0,1,6,1,5,1,7.3400,7.3400,0,'2026-03-05'),
  (16,'CSTCB','CoreShares Top50 Tracker Fund B',0,0,6,NULL,5,1,1.0689,1.0689,0,'2026-03-05'),
  (17,'ETF500','1nvest S&P500 Index Feeder ETF',0,1,3,1,1,1,274.1600,274.1600,0,'2026-03-05'),
  (18,'ETF5IT','1nvest S&P500 Info Tech Index Feeder ETF',0,1,3,1,1,1,11.5500,11.5500,0,'2026-03-05'),
  (19,'ETFBND','1nvest SA Bond ETF',0,1,4,1,1,1,74.9800,74.9800,0,'2026-03-05'),
  (20,'ETFGGB','1nvest G7 Global Government Bond Index Feeder ETF',0,1,4,1,1,1,96.5100,96.5100,0,'2026-03-05'),
  (21,'ETFGLD','1nvest Gold ETF',0,1,1,1,1,1,309.3900,309.3900,0,'2026-03-05'),
  (22,'ETFGRE','1nvest Global REIT Index Feeder ETF',0,1,6,1,1,1,17.9800,17.9800,0,'2026-03-05'),
  (23,'ETFPLD','1nvest Palladium ETF',0,1,1,1,1,1,367.5900,367.5900,0,'2026-03-05'),
  (24,'ETFPLT','1nvest Platinum ETF',0,1,1,1,1,1,149.0700,149.0700,0,'2026-03-05'),
  (25,'ETFRHO','1nvest Rhodium ETF',0,1,1,1,1,1,2169.3800,2169.3800,0,'2026-03-05'),
  (26,'ETFSAP','1nvest SA Property ETF',0,1,6,1,1,1,23.7700,23.7700,0,'2026-03-05'),
  (27,'ETFSWX','1nvest SWIX 40 ETF',0,1,3,1,1,1,10.3300,10.3300,0,'2026-03-05'),
  (28,'ETFT40','1nvest Top 40 ETF',0,1,3,1,1,1,50.9900,50.9900,0,'2026-03-05'),
  (29,'ETFWLD','1nvest MSCI World Index Feeder ETF',0,1,3,1,1,1,52.5100,52.5100,0,'2026-03-05'),
  (30,'GIVISA','NewFunds S&P GIVI SA Top 50 ETF',0,1,3,1,2,1,35.8900,35.8900,0,'2026-03-05'),
  (31,'GLD','NewGold ETF',0,1,1,1,2,1,296.3100,296.3100,0,'2026-03-05'),
  (32,'MAPPSG','NewFunds MAPPS Growth ETF',0,1,5,1,2,1,21.6300,21.6300,0,'2026-03-05'),
  (33,'MAPPSP','NewFunds MAPPS Protect ETF',0,1,5,1,2,1,38.0700,38.0700,0,'2026-03-05'),
  (34,'NEWEUR','NewWave Euro ETN',0,1,2,2,2,1,19.1700,19.1700,0,'2026-03-05'),
  (35,'NEWGBP','NewWave Pound Sterling ETN',0,1,2,2,2,1,21.0700,21.0700,0,'2026-03-05'),
  (36,'NEWPLT','NewWave Platinum ETN',0,1,1,2,2,1,148.3000,148.3000,0,'2026-03-05'),
  (37,'NEWSLV','NewWave Silver ETN',0,1,1,2,2,1,4.2300,4.2300,0,'2026-03-05'),
  (38,'NEWUSD','NewWave US Dollar ETN',0,1,2,2,2,1,16.2400,16.2400,0,'2026-03-05'),
  (39,'NFEDEF','NewFunds Volatility Managed Defensive Equity ETF',0,1,3,1,2,1,9.4300,9.4300,0,'2026-03-05'),
  (40,'NFEHGE','NewFunds Volatility Managed High Growth Equity ETF',0,1,3,1,2,1,8.3200,8.3200,0,'2026-03-05'),
  (41,'NFEMOD','NewFunds Volatility Managed Moderate Equity ETF',0,1,3,1,2,1,8.5500,8.5500,0,'2026-03-05'),
  (42,'NFEMOM','NewFunds Equity Momentum',0,1,3,1,2,1,34.7400,34.7400,0,'2026-03-05'),
  (43,'NFEVAL','NewFunds Value Equity ETF',0,1,3,1,2,1,7.2700,7.2700,0,'2026-03-05'),
  (44,'NFEVOL','NewFunds Low Volatility ETF',0,1,3,1,2,1,8.3300,8.3300,0,'2026-03-05'),
  (45,'NFGOVI','NewFunds Govi',0,1,4,1,2,1,69.2800,69.2800,0,'2026-03-05'),
  (46,'NFILBI','NewFunds ILBI',0,1,4,1,2,1,67.9000,67.9000,0,'2026-03-05'),
  (47,'NFNAMB','NewFunds S&P Namibia Bond ETF',0,1,4,1,2,1,14.9800,14.9800,0,'2026-03-05'),
  (48,'NFSH40','NewFunds Shariah Top 40 ETF',0,1,3,1,2,1,3.3200,3.3200,0,'2026-03-05'),
  (49,'NFTRCI','NewFunds TRACI 3 Month ETF',0,1,4,1,2,1,27.4300,27.4300,0,'2026-03-05'),
  (50,'NGPLD','NewPalladium ETF',0,1,1,1,2,1,367.1000,367.1000,0,'2026-03-05'),
  (51,'NGPLT','NewPlat ETF',0,1,1,1,2,1,147.1900,147.1900,0,'2026-03-05'),
  (52,'ASHGEQ','Ashburton Global 1200 Equity',0,0,3,1,3,1,58.8500,58.8500,0,'2026-03-05'),
  (53,'ASHINF','Ashburton Inflation ETF',0,1,4,1,3,1,19.5100,19.5100,0,'2026-03-05'),
  (54,'ASHMID','Ashburton MidCap',0,1,3,1,3,1,5.6800,5.6800,0,'2026-03-05'),
  (55,'ASHT40','Ashburton Top 40',0,1,3,1,3,1,51.0400,51.0400,0,'2026-03-05'),
  (56,'ASHWGB','Ashburton World Government Bond ETF',0,1,4,1,3,1,8.7500,8.7500,0,'2026-03-05'),
  (57,'AMIB50','AMI Big50 ex-SA ETF',0,1,3,1,4,1,10.8700,10.8700,0,'2026-03-05'),
  (58,'AMIRE','AMI Real Estate ex-SA ETF',0,1,6,1,4,1,0.0000,0.0000,0,'2026-03-05'),
  (62,'DCCUS2','FirstRand 2YR Dollar Custodial Certificates',0,1,4,1,6,1,1654.3500,1654.3500,0,'2026-03-05'),
  (63,'DCCUSD','FirstRand US Dollar Custodial Certificates',0,1,4,1,6,1,1778.8500,1778.8500,0,'2026-03-05'),
  (64,'KCCGLD','FirstRand Krugerrand Custodial Certificates',0,1,1,1,6,1,32454.0000,32454.0000,0,'2026-03-05'),
  (65,'SWXTR2','Investec SWIX Top 40',0,1,3,2,9,1,0.0000,0.0000,0,'2026-03-05'),
  (66,'TOPTR2','IB TOP40 TR2 ETN',0,1,3,2,9,1,0.0000,0.0000,0,'2026-03-05'),
  (67,'STX40','Satrix 40',0,1,3,1,10,1,51.1400,51.1400,0,'2026-03-05'),
  (68,'STX500','Satrix S&P 500 Feeder ETF',0,1,3,1,10,1,54.9800,54.9800,0,'2026-03-05'),
  (69,'STXDIV','Satrix Dividend Plus ETF',0,1,3,1,10,1,2.1100,2.1100,0,'2026-03-05'),
  (70,'STXEMG','Satrix MSCI Emerging Markets Feeder Portfolio',0,1,3,1,10,1,49.6000,49.6000,0,'2026-03-05'),
  (71,'STXFIN','Satrix FINI 15 ETF',0,1,3,1,10,1,10.0100,10.0100,0,'2026-03-05'),
  (72,'STXILB','Satrix Inflation-Linked Bond ETF',0,1,4,1,10,1,5.8200,5.8200,0,'2026-03-05'),
  (73,'STXIND','Satrix Capped INDI 25 ETF',0,1,3,1,10,1,70.3900,70.3900,0,'2026-03-05'),
  (74,'STXMMT','Satrix Momentum Portfolio ETF',0,1,3,1,10,1,9.5200,9.5200,0,'2026-03-05'),
  (75,'STXNDQ','Satrix Nasdaq 100 Feeder ETF',0,1,3,1,10,1,101.6800,101.6800,0,'2026-03-05'),
  (76,'STXPRO','Satrix Property ETF',0,1,6,1,10,1,6.8900,6.8900,0,'2026-03-05'),
  (77,'STXQUA','Satrix Quality South Africa ETF',0,1,3,1,10,1,7.0900,7.0900,0,'2026-03-05'),
  (78,'STXRAF','Satrix RAFI 40 ETF',0,1,3,1,10,1,13.0700,13.0700,0,'2026-03-05'),
  (79,'STXRES','Satrix RESI 10 ETF',0,1,3,1,10,1,56.8000,56.8000,0,'2026-03-05'),
  (80,'STXSWX','Satrix SWIX 40 ETF',0,1,3,1,10,1,10.3400,10.3400,0,'2026-03-05'),
  (81,'STXWDM','Satrix MSCI World Equity Feeder ETF',0,1,3,1,10,1,52.9300,52.9300,0,'2026-03-05'),
  (82,'SBACI','Standard Bank Africa Commodity Index ETN',0,0,1,2,12,1,12.5400,12.5400,0,'2026-03-05'),
  (83,'SBACOP','Standard Bank Copper ETN',0,1,1,2,12,1,18.1200,18.1200,0,'2026-03-05'),
  (84,'SBACRN','Standard Bank Corn ETN',0,1,1,2,12,1,6.8600,6.8600,0,'2026-03-05'),
  (85,'SBAEI','Standard Bank Africa Equity Index ETN',0,0,3,2,12,1,12.7300,12.7300,0,'2026-03-05'),
  (86,'SBAG1','Standard Bank Gold-Linker ETN',0,0,NULL,NULL,12,1,161.0700,161.0700,0,'2026-03-05'),
  (87,'SBAOIL','Standard Bank Oil ETF',0,1,1,2,12,1,7.3300,7.3300,0,'2026-03-05'),
  (88,'SBAPD1','Standard Bank Palladium-Linker ETF',0,0,NULL,NULL,12,1,230.7300,230.7300,0,'2026-03-05'),
  (89,'SBAPL1','Standard Bank Platinum-Linker ETN',0,0,NULL,NULL,12,1,135.5200,135.5200,0,'2026-03-05'),
  (90,'SBAS1','Standard Bank Silver Linker ETN',0,0,NULL,NULL,12,1,163.4200,163.4200,0,'2026-03-05'),
  (91,'SBAWHT','Standard Bank Wheat ETN',0,1,1,2,12,1,7.7900,7.7900,0,'2026-03-05'),
  (92,'SYG4IR','Sygnia Itrix 4th Industrial Revolution Global Equity ETF',0,1,3,1,11,1,37.1200,37.1200,0,'2026-03-05'),
  (93,'SYG500','Sygnia Itrix S&P 500 ETF',0,1,3,1,11,1,55.3200,55.3200,0,'2026-03-05'),
  (94,'SYGEU','Sygnia Itrix Euro Stoxx 50 ETF',0,1,3,1,11,1,64.0800,64.0800,0,'2026-03-05'),
  (95,'SYGJP','Sygnia Itrix MSCI Japan Index ETF',0,1,3,1,11,1,0.0000,0.0000,0,'2026-03-05'),
  (96,'SYGP','Sygnia Itrix Global Property ETF',0,1,6,1,11,1,40.4800,40.4800,0,'2026-03-05'),
  (97,'SYGSW4','Sygnia Itrix SWIX 40 ETF',0,1,3,1,11,1,10.3600,10.3600,0,'2026-03-05'),
  (98,'SYGT40','Sygnia Itrix Top 40 ETF',0,1,3,1,11,1,51.3200,51.3200,0,'2026-03-05'),
  (99,'SYGUK','Sygnia Itrix FTSE100 ETF',0,1,3,1,11,1,0.0000,0.0000,0,'2026-03-05'),
  (100,'SYGUS','Sygnia Itrix MSCI USA Index ETF',0,1,3,1,11,1,51.8200,51.8200,0,'2026-03-05'),
  (101,'SYGWD','Sygnia Itrix MSCI World',0,1,3,1,11,1,39.0000,39.0000,0,'2026-03-05'),
  (105,'Income','ETFSA Income Model',0,1,NULL,NULL,7,2,0.0000,0.0000,0,'2026-03-05'),
  (106,'Balanced','ETFSA Balanced Model',0,1,NULL,NULL,7,2,0.0000,0.0000,0,'2026-03-05'),
  (107,'Equity','ETFSA Equity Model',0,0,NULL,NULL,7,2,0.0000,0.0000,0,'2026-03-05'),
  (108,'Internatio','ETFSA International Model',0,1,NULL,NULL,7,2,0.0000,0.0000,0,'2026-03-05'),
  (109,'STXGOV','Satrix SA Bond Portfolio ETF',0,1,4,1,10,1,7.4300,7.4300,0,'2026-03-05'),
  (147,'CMMB','Coronation Money Market Fund P',1,1,4,3,8,1,1.0000,1.0000,0,'2026-03-05'),
  (148,'STXCHN','Satrix MSCI China Feeder Portfolio ETF',0,1,3,1,10,1,54.4300,54.4300,0,'2026-03-05'),
  (149,'STXGBD','Satrix Global Aggregate Bond Feeder ETF',0,1,4,1,10,1,46.8200,46.8200,0,'2026-03-05'),
  (150,'ASHEQF','Ashburton Global 1200 FOF ETF',0,1,3,1,3,1,56.1500,56.1500,0,'2026-03-05'),
  (151,'STXEME','Satrix MSCI EM ESG Enhanced Feeder Portfolio',0,1,3,1,10,1,44.8500,44.8500,0,'2026-03-05'),
  (152,'STXESG','Satrix MSCI World ESG Enhanced Feeder Portfolio',0,1,3,1,10,1,47.0600,47.0600,0,'2026-03-05'),
  (153,'SHARECASHZAR','Share Cash',0,1,1,3,7,1,0.0000,0.0000,0,'2026-03-05');
  SET IDENTITY_INSERT [Instruments] OFF;
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
