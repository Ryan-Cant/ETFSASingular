namespace EtfSA.Notifications.App.Templates;

using Neo.NotificationServer.Models;

/// <summary>
/// Model for the OTP verification SMS notification.
/// </summary>
public class SmsOtpModel : NotificationModel
{
    /// <summary>
    /// Gets or sets the investor's display name.
    /// </summary>
    public string RecipientName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the one-time password code.
    /// </summary>
    public string OtpCode { get; set; } = string.Empty;

    /// <summary>
    /// Returns example data for template preview.
    /// </summary>
    /// <returns>A <see cref="SmsOtpModel"/> populated with sample data for template preview.</returns>
    public static SmsOtpModel GetExampleData() => new SmsOtpModel
    {
        RecipientName = "John Smith",
        OtpCode = "1234",
        Recipient = new Recipient { CellNumber = "+27821234567" },
    };
}
