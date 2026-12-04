const tabela = document.getElementById("tabela-veiculos");
const mensagemErro = document.getElementById("mensagem-erro");

async function carregarVeiculos() {
    try {
        const veiculos = await chamarApi("/veiculos");

        tabela.innerHTML = "";

        if (veiculos.length === 0) {
            tabela.appendChild(criarLinhaVazia(7, "Nenhum veículo cadastrado."));
            return;
        }

        for (const veiculo of veiculos) {
            const linha = document.createElement("tr");

            linha.appendChild(criarCelula(veiculo.placa, "placa"));
            linha.appendChild(criarCelula(veiculo.marca));
            linha.appendChild(criarCelula(veiculo.modelo));
            linha.appendChild(criarCelula(veiculo.ano));
            linha.appendChild(criarCelula(veiculo.tipo));
            linha.appendChild(criarCelulaStatus(veiculo.status));
            linha.appendChild(criarCelulaAcoes(
                criarLinkAcao("Editar", `veiculo-form.html?id=${veiculo.id}`),
                criarBotaoRemover(() => removerVeiculo(veiculo))
            ));

            tabela.appendChild(linha);
        }
    } catch (erro) {
        mensagemErro.textContent = erro.message;
    }
}

async function removerVeiculo(veiculo) {
    if (!confirm(`Remover o veículo ${veiculo.placa}? Essa ação não pode ser desfeita.`)) {
        return;
    }

    mensagemErro.textContent = "";

    try {
        await chamarApi(`/veiculos/${veiculo.id}`, { method: "DELETE" });
        await carregarVeiculos();
    } catch (erro) {
        mensagemErro.textContent = erro.message;
    }
}

carregarVeiculos();
