namespace Tambayan.Services;

public static class PasswordResetServiceExtensions
{
    // One line in Program.cs: builder.Services.AddPasswordReset(builder.Configuration);
    public static IServiceCollection AddPasswordReset(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataProtection();   // already on by default; makes it explicit
        services.Configure<EmailSettings>(configuration.GetSection("Email"));
        services.AddSingleton<IPasswordResetTokenService, PasswordResetTokenService>();
        services.AddSingleton<IPasswordResetEmailSender, PasswordResetEmailSender>();
        return services;
    }
}
