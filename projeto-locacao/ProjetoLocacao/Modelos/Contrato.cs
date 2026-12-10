namespace ProjetoLocacao.Modelos;

public enum StatusContrato
{
    Registrado,
    Liberado
}

public class Contrato
{
    public int Numero { get; set; }
    public string Cliente { get; set; }
    public DateTime DataSaida { get; set; }
    public DateTime DataRetorno { get; set; }
    public List<ItemContrato> ItensContratados { get; set; }
    public Stack<Equipamento> ItensLiberados { get; set; }
    public StatusContrato Status { get; set; }

    public Contrato(int numero, string cliente, DateTime dataSaida, DateTime dataRetorno)
    {
        Numero = numero;
        Cliente = cliente;
        DataSaida = dataSaida;
        DataRetorno = dataRetorno;
        ItensContratados = new List<ItemContrato>();
        ItensLiberados = new Stack<Equipamento>();
        Status = StatusContrato.Registrado;
    }
}
