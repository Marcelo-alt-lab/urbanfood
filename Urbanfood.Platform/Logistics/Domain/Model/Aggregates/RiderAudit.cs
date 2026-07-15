using Urbanfood.Platform.Shared.Domain.Model.Entities;

namespace Urbanfood.Platform.Logistics.Domain.Model.Aggregates;

public partial class Rider : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}