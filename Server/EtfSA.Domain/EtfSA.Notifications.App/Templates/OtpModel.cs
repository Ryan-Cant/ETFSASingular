namespace EtfSA.Notifications.App.Templates;

using Neo.NotificationServer.Models;

/// <summary>
/// Model for the OTP verification email.
/// </summary>
public class OtpModel : NotificationModel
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
    /// <returns>An <see cref="OtpModel"/> populated with sample data for template preview.</returns>
    public static OtpModel GetExampleData() => new OtpModel
    {
        RecipientName = "John Smith",
        OtpCode = "123456",
        Recipient = new Recipient { EmailAddress = "john.smith@example.com" },
    };
}
