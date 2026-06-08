using MediatR;

namespace SlcAgricola.Meteorologia.Application;

public record GetRegistrosMeteorologicosQuery(
    int FazendaId, 
    int LavouraId, 
    DateTime DataHora) : IRequest<IAsyncEnumerable<RegistroMeteorologicoDto>>;