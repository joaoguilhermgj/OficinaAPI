const mensagemErro = document.getElementById("mensagem-erro");

const parametros = new URLSearchParams(window.location.search);
const idCliente = parametros.get("id");

function preencherCampo(id, valor) {
    document.getElementById(id).textContent = valor || "Não informado";
}

async function carregarFicha() {
    if (idCliente === null) {
        window.location.href = "clientes.html";
        return;
    }

    try {
        const cliente = await chamarApi(`/clientes/${encodeURIComponent(idCliente)}`);

        document.getElementById("nome-cliente").textContent = cliente.nome;
        document.title = `Oficina - ${cliente.nome}`;
        document.getElementById("link-editar").href = `cliente-form.html?id=${cliente.id}`;

        preencherCampo("cpf", formatarCpf(cliente.cpf));
        preencherCampo("telefone", cliente.telefone);
        preencherCampo("email", cliente.email);
        preencherCampo("data-cadastro", new Date(cliente.dataCadastro + "Z").toLocaleDateString("pt-BR"));

        if (cliente.veiculos.length === 0) {
            document.getElementById("sem-veiculos").hidden = false;
            return;
        }

        document.getElementById("cartao-veiculos").hidden = false;
        const tabela = document.getElementById("tabela-veiculos");

        for (const veiculo of cliente.veiculos) {
            const linha = document.createElement("tr");

            linha.appendChild(criarCelula(veiculo.placa, "placa"));
            linha.appendChild(criarCelula(veiculo.marca));
            linha.appendChild(criarCelula(veiculo.modelo));
            linha.appendChild(criarCelula(veiculo.ano));
            linha.appendChild(criarCelulaStatus(veiculo.status));
            linha.appendChild(criarCelulaAcoes(
                criarLinkAcao("Editar", `veiculo-form.html?id=${veiculo.id}`)
            ));

            tabela.appendChild(linha);
        }
    } catch (erro) {
        mensagemErro.textContent = erro.message;
    }
}

carregarFicha();
