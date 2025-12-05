using System.Reflection.Metadata.Ecma335;
using Microsoft.VisualBasic;
using ProductAggregator.Domain.VendorAggregate;

namespace ProductAggregator.Test.Builder;

public class VendorBuilder
{
    VendorId Id = VendorId.From(Guid.NewGuid());
    VendorName Name = VendorName.From("Rimi");
    
    public VendorBuilder WithId(Guid id)
    {
        Id = VendorId.From(id);
        return this;
    }
    
    public VendorBuilder WithName(string name)
    {
        Name = VendorName.From(name);
        return this;
    }
    
    public Vendor Build()
    {
        return new Vendor(Id, Name);
    }
}