namespace SlcAgricola.Meteorologia.Domain;

public class EstacaoMeteorologica : Equipamento
{
    public string Nome { get; private set; }

    public EstacaoMeteorologica(string nome, double latitude, double longitude) 
        : base(latitude, longitude)
    {
        ValidarNome(nome);
        Nome = nome;
    }

    public void AlterarNome(string novoNome)
    {
        ValidarNome(novoNome);
        Nome = novoNome;
    }

    private void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da estação meteorológica não pode ser nulo ou vazio.");
        }
    }
}