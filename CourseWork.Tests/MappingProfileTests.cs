using AutoMapper;
using CourseWork.Infrastructure.Mapping;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CourseWork.Tests;

public class MappingProfileTests
{
    [Fact]
    public void MappingProfile_ConfigurationIsValid()
    {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        }, NullLoggerFactory.Instance);

        configuration.AssertConfigurationIsValid();
    }
}