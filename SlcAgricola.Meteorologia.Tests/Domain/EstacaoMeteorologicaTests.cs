using FluentAssertions;
using SlcAgricola.Meteorologia.Domain;

namespace SlcAgricola.Meteorologia.Tests;

public class EstacaoMeteorologicaTests
{
    [Fact]
    public void AlterarNome_ComNomeValido_DeveAtualizarNome()
    {
        // Arrange
        var estacao = new EstacaoMeteorologica("Estação Norte", -29.0, -51.0);

        // Act
        estacao.AlterarNome("Estação Sul");

        // Assert
        estacao.Nome.Should().Be("Estação Sul");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void AlterarNome_ComNomeInvalido_DeveLancarExcecao(string nomeInvalido)
    {
        // Arrange
        var estacao = new EstacaoMeteorologica("Estação Original", -29.0, -51.0);

        // Act
        Action acao = () => estacao.AlterarNome(nomeInvalido);

        // Assert
        acao.Should().Throw<ArgumentException>()
            .WithMessage("O nome da estação meteorológica não pode ser nulo ou vazio.");
    }
}