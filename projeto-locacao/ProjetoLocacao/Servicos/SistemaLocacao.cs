using ProjetoLocacao.Modelos;

namespace ProjetoLocacao.Servicos;

public class SistemaLocacao
{
    public List<TipoEquipamento> Tipos { get; } = new();
    public List<Contrato> Contratos { get; } = new();
    public List<Contrato> ContratosLiberados { get; } = new();

    private int proximoCodigoTipo = 1;
    private int proximoNumeroContrato = 1;

    public TipoEquipamento CadastrarTipo(string nome, decimal valorDiaria)
    {
        var tipo = new TipoEquipamento(proximoCodigoTipo++, nome, valorDiaria);
        Tipos.Add(tipo);
        return tipo;
    }

    public Equipamento CadastrarEquipamento(int codigoTipo, string patrimonio, bool avariado)
    {
        var tipo = BuscarTipo(codigoTipo) ?? throw new InvalidOperationException("Tipo de equipamento não encontrado.");
        if (tipo.Equipamentos.Any(e => e.Patrimonio.Equals(patrimonio, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Já existe equipamento com este patrimônio.");

        var equipamento = new Equipamento(patrimonio);
        equipamento.Avariado = avariado;
        tipo.Equipamentos.Add(equipamento);
        if (!equipamento.Avariado)
            tipo.Disponiveis.Enqueue(equipamento);
        return equipamento;
    }

    public Contrato CadastrarContrato(string cliente, DateTime dataSaida, DateTime dataRetorno)
    {
        if (dataRetorno.Date < dataSaida.Date)
            throw new InvalidOperationException("A data de retorno não pode ser anterior à data de saída.");

        var contrato = new Contrato(proximoNumeroContrato++, cliente, dataSaida, dataRetorno);
        Contratos.Add(contrato);
        return contrato;
    }

    public TipoEquipamento? BuscarTipo(int codigo)
    {
        return Tipos.FirstOrDefault(t => t.Codigo == codigo);
    }

    public Contrato? BuscarContrato(int numero)
    {
        return Contratos.FirstOrDefault(c => c.Numero == numero);
    }

    public Contrato? BuscarContratoLiberado(int numero)
    {
        return ContratosLiberados.FirstOrDefault(c => c.Numero == numero);
    }

    public void AdicionarItemContrato(Contrato contrato, int codigoTipo, int quantidade)
    {
        var tipo = BuscarTipo(codigoTipo) ?? throw new InvalidOperationException("Tipo de equipamento não encontrado.");
        if (quantidade <= 0)
            throw new InvalidOperationException("A quantidade deve ser maior que zero.");
        if (contrato.Status != StatusContrato.Registrado)
            throw new InvalidOperationException("O contrato já foi liberado.");
        if (contrato.ItensContratados.Any(i => i.Tipo.Codigo == codigoTipo))
            throw new InvalidOperationException("Este tipo já foi incluído no contrato.");

        contrato.ItensContratados.Add(new ItemContrato(tipo, quantidade));
    }

    public void LiberarContrato(int numero)
    {
        var contrato = BuscarContrato(numero) ?? throw new InvalidOperationException("Contrato não encontrado.");
        if (contrato.Status != StatusContrato.Registrado)
            throw new InvalidOperationException("O contrato já foi liberado.");
        if (contrato.ItensContratados.Count == 0)
            throw new InvalidOperationException("O contrato não possui equipamentos.");

        foreach (var item in contrato.ItensContratados)
        {
            if (item.Tipo.Disponiveis.Count < item.Quantidade)
                throw new InvalidOperationException($"Não há equipamentos disponíveis do tipo {item.Tipo.Nome}.");
        }

        foreach (var item in contrato.ItensContratados)
        {
            for (var i = 0; i < item.Quantidade; i++)
            {
                var equipamento = item.Tipo.Disponiveis.Dequeue();
                equipamento.Locado = true;
                contrato.ItensLiberados.Push(equipamento);
            }
        }

        contrato.Status = StatusContrato.Liberado;
        Contratos.Remove(contrato);
        ContratosLiberados.Add(contrato);
    }

    public Equipamento DevolverProximoEquipamento(int numero, bool avariado)
    {
        var contrato = BuscarContratoLiberado(numero) ?? throw new InvalidOperationException("Contrato liberado não encontrado.");
        if (contrato.ItensLiberados.Count == 0)
            throw new InvalidOperationException("Todos os equipamentos já foram devolvidos.");

        var equipamento = contrato.ItensLiberados.Pop();
        equipamento.Locado = false;
        equipamento.Avariado = avariado;
        var tipo = Tipos.First(t => t.Equipamentos.Contains(equipamento));
        if (!equipamento.Avariado)
            tipo.Disponiveis.Enqueue(equipamento);
        return equipamento;
    }

    public decimal FinalizarDevolucao(int numero)
    {
        var contrato = BuscarContratoLiberado(numero) ?? throw new InvalidOperationException("Contrato liberado não encontrado.");
        if (contrato.ItensLiberados.Count > 0)
            throw new InvalidOperationException("Ainda existem equipamentos para devolver.");

        var dias = (contrato.DataRetorno.Date - contrato.DataSaida.Date).Days;
        if (dias == 0)
            dias = 1;
        var valor = contrato.ItensContratados.Sum(i => i.Tipo.ValorDiaria * i.Quantidade) * dias;
        ContratosLiberados.Remove(contrato);
        return valor;
    }
}
