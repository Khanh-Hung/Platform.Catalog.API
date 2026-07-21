using System.ComponentModel.DataAnnotations.Schema;

namespace Catalog.API.Infrastructure.Persistence.Models;

[Table("ProductCoverImages")]
public sealed class ProductCoverImageModel : ProductAssetModel
{
}
