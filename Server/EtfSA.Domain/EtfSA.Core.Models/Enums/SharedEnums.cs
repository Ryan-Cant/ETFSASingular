namespace EtfSA.Core.Models.Enums;

public enum DataFrequency
{
    Daily = 1,
    Weekly = 2,
    Monthly = 3,
    Quarterly = 4,
    Yearly = 5
}

public enum PaymentMethod
{
    EFT = 1,
    DirectDebit = 2
}

public enum InvestmentType
{
    OnceOffInvestment = 1,
    RecurringInvestment = 2
}

public enum IDType
{
    IDBook = 1,
    IDCard = 2,
    Passport = 3
}

public enum Gender
{
    Male = 1,
    Female = 2
}

public enum DocumentType
{
    Identity = 1,
    ProofOfAddress = 2,
    BankStatement = 3,
    ProofOfBankingDetail = 4,
    TaxDocument = 5,
    DebitOrderAuthority = 8,
    ThirdPartyDebitOrderAuthority = 9,
    TaxCertificate = 11
}

public enum IDCheckResult
{
    Ok = 1,
    InvalidIDNumber = 2,
    IdAlreadyExists = 3
}
