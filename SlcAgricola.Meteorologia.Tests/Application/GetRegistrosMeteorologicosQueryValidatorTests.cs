using FluentAssertions;
using SlcAgricola.Meteorologia.Application;

namespace SlcAgricola.Meteorologia.Tests;

public class GetRegistrosMeteorologicosQueryValidatorTests
{
    private readonly GetRegistrosMeteorologicosQueryValidator _validator;

    public GetRegistrosMeteorologicosQueryValidatorTests()
    {
        _validator = new GetRegistrosMeteorologicosQueryValidator();
    }

    [Fact]
    public void Validar_ComDadosCorretos_NaoDeveTerErros()
    {
        // Arrange
        var query = new GetRegistrosMeteorologicosQuery(1, 2346, DateTime.UtcNow);

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validar_ComFazendaIdInvalido_DeveTerErro()
    {
        // Arrange
        var query = new GetRegistrosMeteorologicosQuery(0, 2346, DateTime.UtcNow);

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "FazendaId");
    }
}