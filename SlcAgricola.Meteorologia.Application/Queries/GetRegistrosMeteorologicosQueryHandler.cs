using System.Runtime.CompilerServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace SlcAgricola.Meteorologia.Application;

public class GetRegistrosMeteorologicosQueryHandler 
    : IRequestHandler<GetRegistrosMeteorologicosQuery, IAsyncEnumerable<RegistroMeteorologicoDto>>
{
    private readonly IApplicationDbContext _context;

    public GetRegistrosMeteorologicosQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public Task<IAsyncEnumerable<RegistroMeteorologicoDto>> Handle(
        GetRegistrosMeteorologicosQuery request, 
        CancellationToken cancellationToken)
    {
        return Task.FromResult(GerarFluxo(request, cancellationToken));
    }

    private async IAsyncEnumerable<RegistroMeteorologicoDto> GerarFluxo(
        GetRegistrosMeteorologicosQuery request, 
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var query = _context.RegistrosInterpolados
            .AsNoTracking()
            .Where(r => r.FazendaId == request.FazendaId 
                     && r.MapaFazendaLavouraId == request.LavouraId 
                     && r.DataHora == request.DataHora)
            .AsAsyncEnumerable();

        await foreach (var r in query.WithCancellation(cancellationToken))
        {
            yield return new RegistroMeteorologicoDto(
                r.MapaFazendaLavouraInterpolacaoId.ToString(),
                r.Coordenada.Y, 
                r.Coordenada.X, 
                r.DataHora,
                r.Temperatura
            );
        }
    }
}