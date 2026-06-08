using NetTopologySuite.Geometries;

namespace SlcAgricola.Meteorologia.Domain;

public class RegistroInterpolado
{
    public int MapaFazendaLavouraInterpolacaoId { get; private set; } 
    public DateTime DataHora { get; private set; }
    public int FazendaId { get; private set; }
    public int MapaFazendaLavouraId { get; private set; }
    public Point Coordenada { get; private set; } = null!;
    public double Temperatura { get; private set; }
    public double VolumeChuva { get; private set; }

    protected RegistroInterpolado() { }
}