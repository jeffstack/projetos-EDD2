using System.Globalization;
using ProjetoLocacao.Modelos;
using ProjetoLocacao.Servicos;

var sistema = new SistemaLocacao();
var cultura = CultureInfo.GetCultureInfo("pt-BR");
var executando = true;

while (executando)
{
    Console.Clear();
    Console.WriteLine("===== PROJETO LOCAÇÃO =====");
    Console.WriteLine("1. Cadastrar tipo de equipamento");
    Console.WriteLine("2. Consultar tipo de equipamento");
    Console.WriteLine("3. Cadastrar equipamento");
    Console.WriteLine("4. Registrar contrato de locação");
    Console.WriteLine("5. Consultar contratos de locação");
    Console.WriteLine("6. Liberar contrato de locação");
    Console.WriteLine("7. Consultar contratos de locação liberados");
    Console.WriteLine("8. Devolver equipamentos de contrato liberado");
    Console.WriteLine("0. Sair");
    Console.Write("Escolha uma opção: ");
    var opcao = Console.ReadLine();
    Console.Clear();

    try
    {
        switch (opcao)
        {
            case "1": CadastrarTipo(); break;
            case "2": ConsultarTipos(); break;
            case "3": CadastrarEquipamento(); break;
            case "4": RegistrarContrato(); break;
            case "5": ConsultarContratos(); break;
            case "6": LiberarContrato(); break;
            case "7": ConsultarLiberados(); break;
            case "8": DevolverContrato(); break;
            case "0": executando = false; continue;
            default: Console.WriteLine("Opção inválida."); break;
        }
    }
    catch (Exception erro)
    {
        Console.WriteLine($"Erro: {erro.Message}");
    }

    if (executando)
    {
        Console.WriteLine("\nPressione ENTER para continuar.");
        Console.ReadLine();
    }
}

void CadastrarTipo()
{
    Console.WriteLine("CADASTRAR TIPO DE EQUIPAMENTO");
    var nome = LerTexto("Nome: ");
    var valor = LerDecimal("Valor da diária: ");
    var tipo = sistema.CadastrarTipo(nome, valor);
    Console.WriteLine($"Tipo cadastrado com o código {tipo.Codigo}.");
}

void ConsultarTipos()
{
    Console.WriteLine("TIPOS DE EQUIPAMENTO");
    if (sistema.Tipos.Count == 0)
    {
        Console.WriteLine("Nenhum tipo cadastrado.");
        return;
    }

    foreach (var tipo in sistema.Tipos)
    {
        Console.WriteLine($"\nCódigo: {tipo.Codigo} | Nome: {tipo.Nome} | Diária: {tipo.ValorDiaria.ToString("C", cultura)}");
        if (tipo.Equipamentos.Count == 0)
        {
            Console.WriteLine("Nenhum item cadastrado.");
            continue;
        }
        foreach (var equipamento in tipo.Equipamentos)
        {
            var situacao = equipamento.Avariado ? "Avariado" : equipamento.Locado ? "Locado" : "Disponível";
            Console.WriteLine($"Patrimônio: {equipamento.Patrimonio} | Situação: {situacao}");
        }
    }
}

void CadastrarEquipamento()
{
    Console.WriteLine("CADASTRAR EQUIPAMENTO");
    MostrarTipos();
    var codigo = LerInteiro("Código do tipo: ");
    var patrimonio = LerTexto("Patrimônio: ");
    var avariado = LerSimNao("Está avariado? (S/N): ");
    sistema.CadastrarEquipamento(codigo, patrimonio, avariado);
    Console.WriteLine("Equipamento cadastrado.");
}

void RegistrarContrato()
{
    Console.WriteLine("REGISTRAR CONTRATO");
    var cliente = LerTexto("Cliente: ");
    var dataSaida = LerData("Data de saída (dd/MM/yyyy): ");
    var dataRetorno = LerData("Data de retorno (dd/MM/yyyy): ");
    var contrato = sistema.CadastrarContrato(cliente, dataSaida, dataRetorno);

    while (true)
    {
        MostrarTipos();
        var codigo = LerInteiro("Código do tipo ou 0 para finalizar: ");
        if (codigo == 0)
            break;
        var quantidade = LerInteiro("Quantidade: ");
        sistema.AdicionarItemContrato(contrato, codigo, quantidade);
        Console.WriteLine("Item incluído no contrato.");
    }

    if (contrato.ItensContratados.Count == 0)
    {
        sistema.Contratos.Remove(contrato);
        throw new InvalidOperationException("O contrato precisa ter pelo menos um tipo de equipamento.");
    }

    Console.WriteLine($"Contrato registrado com o número {contrato.Numero}.");
}

void ConsultarContratos()
{
    Console.WriteLine("CONTRATOS DE LOCAÇÃO");
    if (sistema.Contratos.Count == 0)
    {
        Console.WriteLine("Nenhum contrato registrado aguardando liberação.");
        return;
    }
    foreach (var contrato in sistema.Contratos)
        MostrarContrato(contrato, false);
}

void LiberarContrato()
{
    Console.WriteLine("LIBERAR CONTRATO");
    var numero = LerInteiro("Número do contrato: ");
    sistema.LiberarContrato(numero);
    Console.WriteLine("Contrato liberado e equipamentos separados.");
}

void ConsultarLiberados()
{
    Console.WriteLine("CONTRATOS LIBERADOS");
    if (sistema.ContratosLiberados.Count == 0)
    {
        Console.WriteLine("Nenhum contrato liberado.");
        return;
    }
    foreach (var contrato in sistema.ContratosLiberados)
        MostrarContrato(contrato, true);
}

void DevolverContrato()
{
    Console.WriteLine("DEVOLVER EQUIPAMENTOS");
    var numero = LerInteiro("Número do contrato: ");
    var contrato = sistema.BuscarContratoLiberado(numero) ?? throw new InvalidOperationException("Contrato liberado não encontrado.");
    var quantidade = contrato.ItensLiberados.Count;
    for (var i = 0; i < quantidade; i++)
    {
        var patrimonio = contrato.ItensLiberados.Peek().Patrimonio;
        var avariado = LerSimNao($"O equipamento {patrimonio} foi devolvido avariado? (S/N): ");
        sistema.DevolverProximoEquipamento(numero, avariado);
    }
    var valor = sistema.FinalizarDevolucao(numero);
    Console.WriteLine($"Equipamentos devolvidos. Valor devido: {valor.ToString("C", cultura)}");
}

void MostrarContrato(Contrato contrato, bool mostrarItens)
{
    Console.WriteLine($"\nContrato: {contrato.Numero} | Cliente: {contrato.Cliente} | Saída: {contrato.DataSaida:dd/MM/yyyy} | Retorno: {contrato.DataRetorno:dd/MM/yyyy}");
    Console.WriteLine("Itens contratados:");
    foreach (var item in contrato.ItensContratados)
        Console.WriteLine($"- {item.Tipo.Nome}: {item.Quantidade}");

    if (mostrarItens)
    {
        Console.WriteLine("Itens liberados:");
        foreach (var equipamento in contrato.ItensLiberados)
            Console.WriteLine($"- {equipamento.Patrimonio}");
    }
}

void MostrarTipos()
{
    if (sistema.Tipos.Count == 0)
        throw new InvalidOperationException("Nenhum tipo de equipamento cadastrado.");
    foreach (var tipo in sistema.Tipos)
        Console.WriteLine($"Código: {tipo.Codigo} | Nome: {tipo.Nome} | Disponíveis: {tipo.Disponiveis.Count}");
}

string LerTexto(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        var valor = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrWhiteSpace(valor))
            return valor;
        Console.WriteLine("Informe um valor.");
    }
}

int LerInteiro(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        if (int.TryParse(Console.ReadLine(), out var valor))
            return valor;
        Console.WriteLine("Informe um número inteiro válido.");
    }
}

decimal LerDecimal(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number, cultura, out var valor) && valor > 0)
            return valor;
        Console.WriteLine("Informe um valor decimal maior que zero.");
    }
}

DateTime LerData(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        if (DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", cultura, DateTimeStyles.None, out var valor))
            return valor;
        Console.WriteLine("Informe a data no formato dd/MM/yyyy.");
    }
}

bool LerSimNao(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        var valor = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
        if (valor == "S")
            return true;
        if (valor == "N")
            return false;
        Console.WriteLine("Informe S para sim ou N para não.");
    }
}
