const tabela = document.getElementById("tabela-veiculos");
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

async function carregarVeiculos() {
    try {
        const veiculos = await chamarApi("/veiculos");

        tabela.innerHTML = "";

        for (const veiculo of veiculos) {
            const linha = document.createElement("tr");

            const valores = [veiculo.placa, veiculo.marca, veiculo.modelo, veiculo.ano, veiculo.tipo, veiculo.status];

            for (const valor of valores) {
                const celula = document.createElement("td");
                celula.textContent = valor;
                linha.appendChild(celula);
            }

            const celulaAcoes = document.createElement("td");

            const linkEditar = document.createElement("a");
            linkEditar.href = `veiculo-form.html?id=${veiculo.id}`;
            linkEditar.textContent = "Editar";
            celulaAcoes.appendChild(linkEditar);

            if (ehAdmin) {
                const botaoRemover = document.createElement("button");
                botaoRemover.type = "button";
                botaoRemover.textContent = "Remover";
                botaoRemover.addEventListener("click", () => removerVeiculo(veiculo));
                celulaAcoes.appendChild(botaoRemover);
            }

            linha.appendChild(celulaAcoes);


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