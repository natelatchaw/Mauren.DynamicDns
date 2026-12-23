using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Host;

/// <summary>
///     Centralized route templates and URL builders for the web host's Razor Components.
/// </summary>
public static class Routes
{
    /// <summary>
    ///     The base path prefix shared by all application routes.
    /// </summary>
    private const String Root = "";

    /// <summary>
    ///     Routes for managing DNS provider accounts.
    /// </summary>
    public static class Providers
    {
        /// <summary>
        ///     The root route listing configured provider accounts (<c>/providers</c>).
        /// </summary>
        public const String Root = $"{Routes.Root}/providers";

        /// <summary>
        ///     The route template for creating a new provider account (<c>/providers/{Provider}/create</c>).
        /// </summary>
        public const String CreateTemplate = $"{Root}/{{Provider}}/create";

        /// <summary>
        ///     The route template for editing an existing provider account (<c>/providers/{Id:guid}/edit</c>).
        /// </summary>
        public const String EditTemplate = $"{Root}/{{Id:guid}}/edit";

        /// <summary>
        ///     The route template for deleting an existing provider account (<c>/providers/{Id:guid}/delete</c>).
        /// </summary>
        public const String DeleteTemplate = $"{Root}/{{Id:guid}}/delete";

        /// <summary>
        ///     Builds the URL for creating a new provider account of the specified <paramref name="provider" /> type.
        /// </summary>
        /// <param name="provider">The DNS provider type to create an account for.</param>
        /// <returns>The route URL for the provider account creation page.</returns>
        public static String Create(ProviderType provider) => $"{Root}/{Slug(provider)}/create";

        /// <summary>
        ///     Builds the URL for editing the provider account with the specified <paramref name="id" />.
        /// </summary>
        /// <param name="id">The unique identifier of the provider account to edit.</param>
        /// <returns>The route URL for the provider account edit page.</returns>
        public static String Edit(Guid id) => $"{Root}/{id}/edit";

        /// <summary>
        ///     Builds the URL for deleting the provider account with the specified <paramref name="id" />.
        /// </summary>
        /// <param name="id">The unique identifier of the provider account to delete.</param>
        /// <returns>The route URL for the provider account deletion page.</returns>
        public static String Delete(Guid id) => $"{Root}/{id}/delete";

        /// <summary>
        ///     Converts a <see cref="ProviderType" /> into its lowercase URL slug.
        /// </summary>
        /// <param name="type">The provider type to convert.</param>
        /// <returns>The URL slug corresponding to <paramref name="type" />.</returns>
        /// <exception cref="NotImplementedException">No route slug has been defined for <paramref name="type" />.</exception>
        private static String Slug(ProviderType type) => type switch
        {
            ProviderType.Route53 => "route53",
            ProviderType.Cloudflare => "cloudflare",

            _ => throw new NotSupportedException($"No supported route for provider '{type}'")
        };
    }

    /// <summary>
    ///     Routes for managing synchronized domains.
    /// </summary>
    public static class Domains
    {
        /// <summary>
        ///     The root route listing configured domains (<c>/domains</c>).
        /// </summary>
        public const String Root = $"{Routes.Root}/domains";

        /// <summary>
        ///     The route template for creating a new synchronized domain (<c>/domains/create</c>).
        /// </summary>
        public const String CreateTemplate = $"{Root}/create";

        /// <summary>
        ///     The route template for editing an existing synchronized domain (<c>/domains/{Id:guid}/edit</c>).
        /// </summary>
        public const String EditTemplate = $"{Root}/{{Id:guid}}/edit";

        /// <summary>
        ///     The route template for deleting an existing synchronized domain (<c>/domains/{Id:guid}/delete</c>).
        /// </summary>
        public const String DeleteTemplate = $"{Root}/{{Id:guid}}/delete";

        /// <summary>
        ///     The route template for managing schedules for a synchronized domain (<c>/domains/{Id:guid}/schedules</c>).
        /// </summary>
        public const String SchedulesTemplate = $"{Root}/{{Id:guid}}/schedules";

        /// <summary>
        ///     Builds the URL for creating a new synchronized domain.
        /// </summary>
        /// <returns>The route URL for the domain creation page.</returns>
        public static String Create() => $"{Root}/create";

        /// <summary>
        ///     Builds the URL for editing the synchronized domain with the specified <paramref name="id" />.
        /// </summary>
        /// <param name="id">The unique identifier of the domain to edit.</param>
        /// <returns>The route URL for the domain edit page.</returns>
        public static String Edit(Guid id) => $"{Root}/{id}/edit";

        /// <summary>
        ///     Builds the URL for deleting the synchronized domain with the specified <paramref name="id" />.
        /// </summary>
        /// <param name="id">The unique identifier of the domain to delete.</param>
        /// <returns>The route URL for the domain deletion page.</returns>
        public static String Delete(Guid id) => $"{Root}/{id}/delete";

        /// <summary>
        ///     Builds the URL for managing schedules of the synchronized domain with the specified <paramref name="id" />.
        /// </summary>
        /// <param name="id">The unique identifier of the domain whose schedules are being managed.</param>
        /// <returns>The route URL for the domain schedules page.</returns>
        public static String Schedules(Guid id) => $"{Root}/{id}/schedules";
    }

    /// <summary>
    ///     Routes for application-wide settings.
    /// </summary>
    public static class Settings
    {
        /// <summary>
        ///     The root route for application settings (<c>/settings</c>).
        /// </summary>
        public const String Root = $"{Routes.Root}/settings";
    }

    /// <summary>
    ///     Routes for the application about page.
    /// </summary>
    public static class About
    {
        /// <summary>
        ///     The root route for the application about page (<c>/about</c>).
        /// </summary>
        public const String Root = $"{Routes.Root}/about";
    }
}
