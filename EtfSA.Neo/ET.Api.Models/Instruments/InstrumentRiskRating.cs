namespace ET.Api.Models.Instruments
{
    public class InstrumentRiskRating : APIModelBase
    {
        /// <summary>
        /// Unique Identifier used to identify an Instrument
        /// </summary>
        public int InstrumentRiskRatingID { get; set; }

        /// <summary>
        /// Risk rating for the instrument.
        /// </summary>
        public int RiskRating { get; set; }

        /// <summary>
        /// Details about the rating
        /// </summary>
        public string Description { get; set; }
    }
}