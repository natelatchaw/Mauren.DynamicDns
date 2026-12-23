using Microsoft.Extensions.Compliance.Classification;

namespace Mauren.DynamicDns.Core.Compliance;

/// <summary>
///     Marks a property, parameter, or field as containing secret data classified under
///     <see cref="DataTaxonomy.Secret" />.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.Field)]
public sealed class SecretDataAttribute() : DataClassificationAttribute(DataTaxonomy.Secret);
