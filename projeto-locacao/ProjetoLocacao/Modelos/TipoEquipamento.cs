namespace ProjetoLocacao.Modelos;

public class TipoEquipamento
{
    public int Codigo { get; set; }
    public string Nome { get; set; }
    public decimal ValorDiaria { get; set; }
    public List<Equipamento> Equipamentos { get; set; }
    public Queue<Equipamento> Disponiveis { get; set; }

    public TipoEquipamento(int codigo, string nome, decimal valorDiaria)
    {
        Codigo = codigo;
        Nome = nome;
        ValorDiaria = valorDiaria;
        Equipamentos = new List<Equipamento>();
        Disponiveis = new Queue<Equipamento>();
    }
}
