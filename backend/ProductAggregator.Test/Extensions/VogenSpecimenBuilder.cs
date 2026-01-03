using AutoFixture.Kernel;
using System.Reflection;

namespace ProductAggregator.Test.Extensions;

public class VogenSpecimenBuilder : ISpecimenBuilder
{
    public object Create(object request, ISpecimenContext context)
    {
        if (request is not Type type) return new NoSpecimen();
        
        var fromMethod = type.GetMethod("From",
            BindingFlags.Public | BindingFlags.Static);
        
        if (fromMethod == null) return new NoSpecimen();
        
        var underLyingType = fromMethod.GetParameters().FirstOrDefault()?.ParameterType;
        if (underLyingType == null) return new NoSpecimen();
        
        var value = context.Resolve(underLyingType);
        return fromMethod.Invoke(null, [value])!;
    }
}

public class VogenCustomization : ICustomization
{
    public void Customize(IFixture fixture)
    {
        fixture.Customizations.Add(new VogenSpecimenBuilder());
    }
}