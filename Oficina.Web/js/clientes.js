const tabela = document.getElementById("tabela-clientes");
const mensagemErro = document.getElementById("mensagem-erro");

async function carregarClientes() {
    try {
        const clientes = await chamarApi("/clientes");

        tabela.innerHTML = "";

        if (clientes.length === 0) {
            tabela.appendChild(criarLinhaVazia(5, "Nenhum cliente cadastrado."));
            return;
        }

        for (const cliente of clientes) {
            const linha = document.createElement("tr");

            linha.appendChild(criarCelula(cliente.nome));
            linha.appendChild(criarCelula(formatarCpf(cliente.cpf)));
            linha.appendChild(criarCelula(cliente.telefone || "—"));
            linha.appendChild(criarCelula(cliente.email || "—"));
            linha.appendChild(criarCelulaAcoes(
                criarLinkAcao("Ver", `cliente-detalhe.html?id=${cliente.id}`),
                criarLinkAcao("Editar", `cliente-form.html?id=${cliente.id}`),
                criarBotaoRemover(() => removerCliente(cliente))
            ));

            tabela.appendChild(linha);
        }
    } catch (erro) {
        mensagemErro.textContent = erro.message;
    }
}

async function removerCliente(cliente) {
    if (!confirm(`Remover o cliente ${cliente.nome}? Essa ação não pode ser desfeita.`)) {
        return;
    }

    mensagemErro.textContent = "";

    try {
        await chamarApi(`/clientes/${cliente.id}`, { method: "DELETE" });
        await carregarClientes();
    } catch (erro) {
        mensagemErro.textContent = erro.message;
    }
}

carregarClientes();
