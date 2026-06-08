using FluentValidation;

namespace SlcAgricola.Meteorologia.Application;

public class GetRegistrosMeteorologicosQueryValidator : AbstractValidator<GetRegistrosMeteorologicosQuery>
{
    public GetRegistrosMeteorologicosQueryValidator()
    {
        RuleFor(x => x.FazendaId)
            .GreaterThan(0)
            .WithMessage("O identificador da Fazenda deve ser maior que zero.");

        RuleFor(x => x.LavouraId)
            .GreaterThan(0)
            .WithMessage("O identificador da Lavoura deve ser maior que zero.");

        RuleFor(x => x.DataHora)
            .NotEmpty()
            .WithMessage("A Data/Hora informada é inválida. Utilize o formato AAAA-MM-DDTHH:mm:ssZ.");
    }
}
