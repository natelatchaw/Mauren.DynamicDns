using Microsoft.Extensions.Compliance.Classification;

namespace Mauren.DynamicDns.Core.Compliance;

/// <summary>
///     Defines the application's data classification taxonomy used by <c>Microsoft.Extensions.Compliance.Redaction</c>.
/// </summary>
public class DataTaxonomy
{
    /// <summary>
    ///     Gets the fully qualified taxonomy name for classifications defined by this type.
    /// </summary>
    public static String TaxonomyName => typeof(DataTaxonomy).FullName!;

    /// <summary>
    ///     Gets the <see cref="DataClassification" /> identifying secret credentials and API keys that must be redacted in
    ///     logs.
    /// </summary>
    public static DataClassification Secret => new(TaxonomyName, nameof(Secret));
}

/// <summary>
///     Marks a property, parameter, or field as containing secret data classified under <see cref="DataTaxonomy.Secret" />
///     .
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.Field)]
public sealed class SecretDataAttribute() : DataClassificationAttribute(DataTaxonomy.Secret);