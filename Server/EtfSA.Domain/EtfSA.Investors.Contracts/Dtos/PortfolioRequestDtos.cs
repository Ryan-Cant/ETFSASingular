using System;
using System.Collections.Generic;

namespace EtfSA.Investors.Contracts.Dtos;

/// <summary>
/// Portfolio response matching the frontend Portfolio model.
/// </summary>
public class PortfolioResponse
{
    /// <summary>Gets or sets the GUID.</summary>
    public Guid Guid { get; set; }

    /// <summary>Gets or sets the portfolio ID.</summary>
    public int PortfolioID { get; set; }

    /// <summary>Gets or sets the portfolio type ID.</summary>
    public int PortfolioTypeID { get; set; }

    /// <summary>Gets or sets when terms were accepted.</summary>
    public DateTime? TermsAcceptedDate { get; set; }

    /// <summary>Gets or sets whether dividends are reinvested.</summary>
    public bool ReinvestDividends { get; set; }
}

/// <summary>
/// Request to create a new portfolio.
/// </summary>
public class PostPortfolioRequest
{
    /// <summary>Gets or sets the portfolio type ID.</summary>
    public int PortfolioTypeID { get; set; }
}

/// <summary>
/// Request to sign a portfolio.
/// </summary>
public class PortfolioSignRequest
{
    /// <summary>Gets or sets the portfolio type ID.</summary>
    public int PortfolioTypeID { get; set; }

    /// <summary>Gets or sets the investor ID.</summary>
    public int InvestorID { get; set; }
}

/// <summary>
/// Request to toggle reinvest dividends.
/// </summary>
public class PortfolioReinvestRequest
{
    /// <summary>Gets or sets the portfolio type ID.</summary>
    public int PortfolioTypeID { get; set; }

    /// <summary>Gets or sets whether to reinvest dividends.</summary>
    public bool ReinvestDividends { get; set; }

    /// <summary>Gets or sets the investor ID.</summary>
    public int InvestorID { get; set; }
}
