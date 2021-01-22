namespace ET.Api.Models
{
  using System;

  public class Portfolio : APIModelBase
  {
    /// <summary>
    /// GUID created in the etfSA database when creating a new portfolio
    /// </summary>
    public Guid Guid { get; set; }

    /// <summary>
    /// Unique Portfolio identifier defined in the etfSA database.
    /// </summary>
    public int PortfolioID { get; set; }

    /// <summary>
    /// Unique Portfolio Type Identifier from the Portfolio Types list.
    /// </summary>
    public int PortfolioTypeID { get; set; }

    /// <summary>
    /// This date will be populated once the user has accepted the Terms for the specific portfolio type.
    /// </summary>
    public DateTime? TermsAcceptedDate { get; set; }

    /// <summary>
    /// Users decision on whether or not to reinvest their dividends.
    /// </summary>
    public bool ReinvestDividends { get; set; }
  }

  public class PostPortfolio
  {
    /// <summary>
    /// Unique Portfolio Type Identifier from the Portfolio Types list.
    /// </summary>
    public int PortfolioTypeID { get; set; }
  }

  //public class PortfolioSign : APIModelBase
  //{
  //  ///  <summary>
  //  ///  GUID relating to the Portfolio that the user is accepting the terms for. 
  //  ///  </summary>
  //  public Guid Guid { get; set; }

  //  ///<summary>
  //  ///User's password, required to verify the user when accepting terms.
  //  ///</summary>
  //  public string Password { get; set; }

  //}

  public class PortfolioSign : APIModelBase
  {
    /// <summary>
    /// Unique Portfolio Type Identifier from the Portfolio Types list.
    /// </summary>
    public int PortfolioTypeID { get; set; }

    /// <summary>
    /// User's password, required to verify the user when accepting terms.
    /// </summary>
    public string Password { get; set; }
  }

  public class PortfolioReinvestDividends : APIModelBase
  {
    /// <summary>
    /// Unique PortfolioID to identify the portfolio
    /// </summary>
    public int PortfolioTypeID { get; set; }

    /// <summary>
    /// Users decision on whether or not to reinvest their dividends
    /// </summary>
    public bool ReinvestDividends { get; set; }
  }

  //public class PortfolioClose : APIModelBase 
  //{ 
  //  public Guid Guid { get; set; }
  //  public int PortfolioTypeID { get; set; }
  //  public string Password { get; set; }
  //  public string OTP { get; set; }
  //}
}