using Mauren.Api.Client;

namespace Mauren.DynamicDns.Infrastructure.DnsProviders.Route53.Endpoints;

/// <summary>
///     The resource record sets of a hosted zone: <c>/hostedzone/{zoneId}/rrset</c>.
/// </summary>
/// <typeparam name="TParentEndpoint">The type of the parent endpoint.</typeparam>
/// <seealso href="https://docs.aws.amazon.com/Route53/latest/APIReference/API_ListResourceRecordSets.html" />
/// <seealso href="https://docs.aws.amazon.com/Route53/latest/APIReference/API_ChangeResourceRecordSets.html" />
public class RecordSetEndpoint<TParentEndpoint> : Endpoint<RecordSetEndpoint<TParentEndpoint>>
    where TParentEndpoint : IEndpoint
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="RecordSetEndpoint{TParentEndpoint}" /> class.
    /// </summary>
    /// <param name="parent">The parent endpoint.</param>
    public RecordSetEndpoint(TParentEndpoint parent) : base(parent, "rrset")
    {
    }

    /// <summary>
    ///     Sets the <c>name</c> query parameter: the record name to start listing from.
    /// </summary>
    /// <param name="name">The record name.</param>
    /// <returns>This endpoint, for chaining.</returns>
    public RecordSetEndpoint<TParentEndpoint> Name(String name)
    {
        return SetQueryParameter("name", name);
    }

    /// <summary>
    ///     Sets the <c>type</c> query parameter: the record type to start listing from (for example <c>A</c>).
    /// </summary>
    /// <param name="type">The record type.</param>
    /// <returns>This endpoint, for chaining.</returns>
    public RecordSetEndpoint<TParentEndpoint> Type(String type)
    {
        return SetQueryParameter("type", type);
    }

    /// <summary>
    ///     Sets the <c>maxitems</c> query parameter: the maximum number of records to return.
    /// </summary>
    /// <param name="count">The maximum number of records.</param>
    /// <returns>This endpoint, for chaining.</returns>
    public RecordSetEndpoint<TParentEndpoint> MaxItems(Int32 count)
    {
        return SetQueryParameter("maxitems", count.ToString());
    }
}