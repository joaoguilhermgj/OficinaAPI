const tabela = document.getElementById("tabela-clientes");
const mensagemErro = document.getElementById("mensagem-erro");

if (!obterToken()) {
    window.location.href = "index.html";
}

const usuario = JSON.parse(localStorage.getItem("usuario") ?? "{}");
const ehAdmin = (usuario.perfis ?? []).includes("Admin");

document.getElementById("nome-usuario").textContent = `Olá, ${usuario.nome ?? ""}`;

document.getElementById("botao-sair").addEventListener("click", () => {
    localStorage.removeItem("token");
    localStorage.removeItem("usuario");
    window.location.href = "index.html";
});

function formatarCpf(cpf) {
    return cpf.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, "$1.$2.$3-$4");
}

async function carregarClientes() {
    try {
        const clientes = await chamarApi("/clientes");

        tabela.innerHTML = "";

        for (const cliente of clientes) {
            const linha = document.createElement("tr");

            const valores = [cliente.nome, formatarCpf(cliente.cpf), cliente.telefone, cliente.email];

            for (const valor of valores) {
                const celula = document.createElement("td");
                celula.textContent = valor;
                linha.appendChild(celula);
            }

            const celulaAcoes = document.createElement("td");

            const linkVer = document.createElement("a");
            linkVer.href = `cliente-detalhe.html?id=${cliente.id}`;
            linkVer.textContent = "Ver";
            celulaAcoes.appendChild(linkVer);

            const linkEditar = document.createElement("a");
            linkEditar.href = `cliente-form.html?id=${cliente.id}`;
            linkEditar.textContent = "Editar";
            celulaAcoes.appendChild(linkEditar);

            if (ehAdmin) {
                const botaoRemover = document.createElement("button");
                botaoRemover.type = "button";
                botaoRemover.textContent = "Remover";
                botaoRemover.addEventListener("click", () => removerCliente(cliente));
                celulaAcoes.appendChild(botaoRemover);
            }

            linha.appendChild(celulaAcoes);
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