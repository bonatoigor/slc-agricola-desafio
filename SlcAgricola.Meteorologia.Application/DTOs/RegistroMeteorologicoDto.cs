namespace SlcAgricola.Meteorologia.Application;

public record RegistroMeteorologicoDto(
    string Id, 
    double Latitude, 
    double Longitude, 
    DateTime DataHora, 
    double ValorMedicao);