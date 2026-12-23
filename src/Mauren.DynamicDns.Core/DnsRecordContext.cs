using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Core;

/// <summary>
///     Supplies the target record, optional zone identifier, and account credentials for a DNS provider operation.
/// </summary>
/// <param name="RecordName">The fully qualified domain name to read or update.</param>
/// <param name="ZoneId">The optional provider-specific hosted zone identifier.</param>
/// <param name="Credential">The decrypted credentials for the managing provider account.</param>
public record DnsRecordContext(
    String RecordName,
    String? ZoneId,
    ProviderCredential Credential);
