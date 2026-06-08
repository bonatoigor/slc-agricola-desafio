namespace SlcAgricola.Meteorologia.Domain;

public abstract class Equipamento
{
    public Guid Id { get; private set; }
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public DateTime DataCadastro { get; private set; }

    protected Equipamento(double latitude, double longitude)
    {
        Id = Guid.NewGuid();
        Latitude = latitude;
        Longitude = longitude;
        DataCadastro = DateTime.UtcNow;
    }

    public void AtualizarCoordenadas(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }
}