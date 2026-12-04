const tabela = document.getElementById("tabela-veiculos");
const mensagemErro = document.getElementById("mensagem-erro");

if (!obterToken()) {
    window.location.href = "index.html";
}

const usuario = JSON.parse(localStorage.getItem("usuario") ?? "{}");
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

            tabela.appendChild(linha);
        }
    } catch (erro) {
        mensagemErro.textContent = erro.message;
    }
}

carregarVeiculos();