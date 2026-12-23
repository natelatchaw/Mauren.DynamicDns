using System.Text.Json;
using System.Text.Json.Serialization;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Infrastructure.Persistence;

/// <summary>
///     Serializes and deserializes <see cref="ProviderCredential" /> subtypes using an explicit <c>$type</c>
///     discriminator without coupling <c>Core</c> entities to <c>System.Text.Json</c> attributes.
/// </summary>
internal sealed class ProviderCredentialJsonConverter : JsonConverter<ProviderCredential>
{
    /// <summary>
    ///     The JSON property name used to discriminate concrete <see cref="ProviderCredential" /> subtypes.
    /// </summary>
    private const String TypeDiscriminatorPropertyName = "$type";

    /// <summary>
    ///     The <c>$type</c> discriminator value for <see cref="Route53Credential" />.
    /// </summary>
    private const String Route53Discriminator = "route53";

    /// <summary>
    ///     The <c>$type</c> discriminator value for <see cref="CloudflareCredential" />.
    /// </summary>
    private const String CloudflareDiscriminator = "cloudflare";

    /// <inheritdoc />
    public override ProviderCredential? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException($"Expected JSON object for {nameof(ProviderCredential)}.");
        }

        using JsonDocument document = JsonDocument.ParseValue(ref reader);
        JsonElement root = document.RootElement;

        if (!root.TryGetProperty(TypeDiscriminatorPropertyName, out JsonElement typeElement) ||
            typeElement.ValueKind != JsonValueKind.String)
        {
            throw new JsonException(
                $"Missing or invalid '{TypeDiscriminatorPropertyName}' discriminator for {nameof(ProviderCredential)}.");
        }

        String? discriminator = typeElement.GetString();
        return discriminator switch
        {
            Route53Discriminator => new Route53Credential(
                ReadRequiredString(root, nameof(Route53Credential.AccessKeyId), options),
                ReadRequiredString(root, nameof(Route53Credential.SecretAccessKey), options)),
            CloudflareDiscriminator => new CloudflareCredential(
                ReadRequiredString(root, nameof(CloudflareCredential.ApiKey), options)),
            _ => throw new JsonException($"Unsupported {nameof(ProviderCredential)} discriminator '{discriminator}'.")
        };
    }

    /// <inheritdoc />
    public override void Write(
        Utf8JsonWriter writer,
        ProviderCredential value,
        JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);

        writer.WriteStartObject();

        switch (value)
        {
            case Route53Credential route53:
                writer.WriteString(TypeDiscriminatorPropertyName, Route53Discriminator);
                writer.WriteString(FormatPropertyName(nameof(Route53Credential.AccessKeyId), options),
                    route53.AccessKeyId);
                writer.WriteString(FormatPropertyName(nameof(Route53Credential.SecretAccessKey), options),
                    route53.SecretAccessKey);
                break;

            case CloudflareCredential cloudflare:
                writer.WriteString(TypeDiscriminatorPropertyName, CloudflareDiscriminator);
                writer.WriteString(FormatPropertyName(nameof(CloudflareCredential.ApiKey), options), cloudflare.ApiKey);
                break;

            default:
                throw new JsonException($"Unsupported {nameof(ProviderCredential)} type '{value.GetType().Name}'.");
        }

        writer.WriteEndObject();
    }

    /// <summary>
    ///     Reads a required non-empty string property from <paramref name="root" /> respecting serializer naming options.
    /// </summary>
    /// <param name="root">The JSON object element to read from.</param>
    /// <param name="propertyName">The CLR property name to look up.</param>
    /// <param name="options">The active serializer options.</param>
    /// <returns>The non-empty string property value.</returns>
    /// <exception cref="JsonException">The property is missing, not a string, or empty/whitespace.</exception>
    private static String ReadRequiredString(
        JsonElement root,
        String propertyName,
        JsonSerializerOptions options)
    {
        String expectedName = FormatPropertyName(propertyName, options);
        if (!TryGetProperty(root, expectedName, propertyName, options.PropertyNameCaseInsensitive,
                out JsonElement element) ||
            element.ValueKind != JsonValueKind.String)
        {
            throw new JsonException($"Missing or invalid '{expectedName}' property for {nameof(ProviderCredential)}.");
        }

        String? value = element.GetString();
        if (String.IsNullOrWhiteSpace(value))
        {
            throw new JsonException($"Property '{expectedName}' cannot be empty.");
        }

        return value;
    }

    /// <summary>
    ///     Attempts to locate a JSON property on <paramref name="root" /> by primary or fallback name.
    /// </summary>
    /// <param name="root">The JSON object element to search.</param>
    /// <param name="primaryName">The naming-policy-converted property name.</param>
    /// <param name="fallbackName">The original CLR property name.</param>
    /// <param name="caseInsensitive">Whether to perform a case-insensitive fallback scan.</param>
    /// <param name="element">When this method returns <see langword="true" />, the matching JSON element.</param>
    /// <returns><see langword="true" /> if the property was found; otherwise <see langword="false" />.</returns>
    private static Boolean TryGetProperty(
        JsonElement root,
        String primaryName,
        String fallbackName,
        Boolean caseInsensitive,
        out JsonElement element)
    {
        if (root.TryGetProperty(primaryName, out element))
        {
            return true;
        }

        if (!String.Equals(primaryName, fallbackName, StringComparison.Ordinal) &&
            root.TryGetProperty(fallbackName, out element))
        {
            return true;
        }

        if (caseInsensitive)
        {
            foreach (JsonProperty property in root.EnumerateObject())
            {
                if (String.Equals(property.Name, primaryName, StringComparison.OrdinalIgnoreCase) ||
                    String.Equals(property.Name, fallbackName, StringComparison.OrdinalIgnoreCase))
                {
                    element = property.Value;
                    return true;
                }
            }
        }

        element = default;
        return false;
    }

    /// <summary>
    ///     Formats <paramref name="propertyName" /> using the configured <see cref="JsonSerializerOptions.PropertyNamingPolicy" />.
    /// </summary>
    /// <param name="propertyName">The CLR property name.</param>
    /// <param name="options">The active serializer options.</param>
    /// <returns>The converted property name, or <paramref name="propertyName" /> when no naming policy is configured.</returns>
    private static String FormatPropertyName(String propertyName, JsonSerializerOptions options) =>
        options.PropertyNamingPolicy?.ConvertName(propertyName) ?? propertyName;
}
