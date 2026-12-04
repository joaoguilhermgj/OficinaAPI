// Funções compartilhadas pelas páginas que exigem login.
// Deve ser carregado depois do api.js e antes do script da página.

if (!obterToken()) {
    window.location.href = "index.html";
}

const usuarioLogado = JSON.parse(localStorage.getItem("usuario") ?? "{}");
const ehAdmin = (usuarioLogado.perfis ?? []).includes("Admin");

const nomesStatus = {
    Disponivel: "Disponível",
    EmManutencao: "Em manutenção"
};

function sair() {
    localStorage.removeItem("token");
    localStorage.removeItem("usuario");
    window.location.href = "index.html";
}

function formatarCpf(cpf) {
    return cpf.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, "$1.$2.$3-$4");
}

function criarCelula(texto, classe) {
    const celula = document.createElement("td");

    if (classe) {
        const destaque = document.createElement("span");
        destaque.className = classe;
        destaque.textContent = texto;
        celula.appendChild(destaque);
    } else {
        celula.textContent = texto;
    }

    return celula;
}

function criarCelulaStatus(status) {
    const classe = status === "EmManutencao" ? "selo selo-manutencao" : "selo selo-disponivel";
    return criarCelula(nomesStatus[status] ?? status, classe);
}

function criarLinkAcao(texto, endereco) {
    const link = document.createElement("a");
    link.className = "acao";
    link.href = endereco;
    link.textContent = texto;
    return link;
}

function criarBotaoRemover(aoClicar) {
    if (!ehAdmin) {
        return null;
    }

    const botao = document.createElement("button");
    botao.type = "button";
    botao.className = "acao acao-perigo";
    botao.textContent = "Remover";
    botao.addEventListener("click", aoClicar);
    return botao;
}

function criarCelulaAcoes(...itens) {
    const celula = document.createElement("td");
    const grupo = document.createElement("div");
    grupo.className = "acoes";

    for (const item of itens) {
        if (item) {
            grupo.appendChild(item);
        }
    }

    celula.appendChild(grupo);
    return celula;
}

function criarLinhaVazia(colunas, texto) {
    const linha = document.createElement("tr");
    const celula = document.createElement("td");
    celula.colSpan = colunas;
    celula.className = "tabela-vazia";
    celula.textContent = texto;
    linha.appendChild(celula);
    return linha;
}

function montarLayout() {
    document.getElementById("nome-usuario").textContent = usuarioLogado.nome ?? "";
    document.getElementById("perfil-usuario").textContent = ehAdmin ? "Administrador" : "Funcionário";
    document.getElementById("botao-sair").addEventListener("click", sair);

    const secaoAtual = document.body.dataset.secao;

    for (const link of document.querySelectorAll(".menu a")) {
        if (link.dataset.secao === secaoAtual) {
            link.classList.add("ativo");
            link.setAttribute("aria-current", "page");
        }
    }
}

montarLayout();
