namespace ProjetoLocacao.Modelos;

public class Equipamento
{
    public string Patrimonio { get; set; }
    public bool Avariado { get; set; }
    public bool Locado { get; set; }

    public Equipamento(string patrimonio)
    {
        Patrimonio = patrimonio;
    }
}
