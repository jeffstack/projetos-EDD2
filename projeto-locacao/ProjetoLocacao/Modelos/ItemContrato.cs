namespace ProjetoLocacao.Modelos;

public class ItemContrato
{
    public TipoEquipamento Tipo { get; set; }
    public int Quantidade { get; set; }

    public ItemContrato(TipoEquipamento tipo, int quantidade)
    {
        Tipo = tipo;
        Quantidade = quantidade;
    }
}
