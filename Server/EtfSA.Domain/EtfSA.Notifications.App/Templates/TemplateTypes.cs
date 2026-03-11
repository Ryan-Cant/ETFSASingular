namespace EtfSA.Notifications.App.Templates;

using Neo.NotificationServer.Models;

/// <summary>
/// Defines all EtfSA notification template types.
/// </summary>
public static class TemplateTypes
{
    /// <summary>
    /// Gets the OTP verification email template type.
    /// </summary>
    public static TemplateType<OtpModel> OtpVerification { get; } = new TemplateType<OtpModel>
    {
        TemplateTypeName = "OTP Verification",
        Description = "One-time password verification email sent to investors during login.",
        ExampleModel = OtpModel.GetExampleData(),
        DefaultTemplate = new TemplateDefinition
        {
            Subject = "Your ETF SA verification code",
            Body = "Hi {{ RecipientName }},<br/><br/>Your one-time verification code is: <strong>{{ OtpCode }}</strong><br/><br/>This code expires in 10 minutes.<br/><br/>If you did not request this, please ignore this email.",
        },
    };

    /// <summary>
    /// Gets the monthly statement email template type.
    /// </summary>
    public static TemplateType<MonthlyStatementModel> MonthlyStatement { get; } = new TemplateType<MonthlyStatementModel>
    {
        TemplateTypeName = "Monthly Statement",
        Description = "Monthly portfolio statement email sent to investors with an attached PDF.",
        ExampleModel = MonthlyStatementModel.GetExampleData(),
        DefaultTemplate = new TemplateDefinition
        {
            Subject = "ETFSA Monthly Statement",
            Body = "Dear {{ RecipientName }},<br/><br/>Please find attached your monthly portfolio statement.<br/><br/>Kind regards,<br/>The ETF SA Team",
        },
    };

    /// <summary>
    /// Gets the SMS OTP verification template type.
    /// </summary>
    public static TemplateType<SmsOtpModel> SmsOtpVerification { get; } = new TemplateType<SmsOtpModel>
    {
        TemplateTypeName = "SMS OTP Verification",
        Description = "One-time password verification SMS sent to investors.",
        ExampleModel = SmsOtpModel.GetExampleData(),
        DefaultTemplate = new TemplateDefinition
        {
            Subject = "ETF SA OTP",
            Body = "Your etfSA OTP is: {{ OtpCode }}. Valid for 30 minutes.",
        },
    };
}
