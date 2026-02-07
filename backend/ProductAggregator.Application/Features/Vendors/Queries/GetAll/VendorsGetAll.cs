using System.Data;
using Dapper;
using MediatR;

namespace ProductAggregator.Application.Features.Vendors.Queries.GetAll;

public record VendorsGetAllRequest() : IRequest<List<VendorDto>>;

public record VendorDto(Guid Id, string Name, string WebsiteUrl, string LogoUrl);

public class VendorsGetAllHandler(IDbConnection db)
    : IRequestHandler<VendorsGetAllRequest, List<VendorDto>>
{
    private readonly IDbConnection _db = db;

    public async Task<List<VendorDto>> Handle(
        VendorsGetAllRequest request,
        CancellationToken cancellationToken
    )
    {
        var sql = """
                SELECT "Id", "Name", "WebsiteUrl", "LogoUrl"
                FROM "Vendors"
            """;

        var vendors = await _db.QueryAsync<VendorDto>(sql);

        return [.. vendors];
    }
}
