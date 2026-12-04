const API_URL = "https://localhost:7277/api";

function obterToken() {
    return localStorage.getItem("token");
}

async function chamarApi(caminho, opcoes = {}) {
    const token = obterToken();

    const resposta = await fetch(`${API_URL}${caminho}`, {
        ...opcoes,
        headers: {
            "Content-Type": "application/json",
            ...(token ? { Authorization: `Bearer ${token}` } : {})
        }
    });

    if (resposta.status === 401) {
        if (token) {
            localStorage.removeItem("token");
            window.location.href = "index.html";
        }
        throw new Error("Email ou senha inválidos.");
    }

    if (resposta.status === 403) {
        throw new Error("Você não tem permissão para essa ação.");
    }

    if (!resposta.ok) {
        const erro = await resposta.json().catch(() => null);
        throw new Error(erro?.detail ?? "Ocorreu um erro inesperado.");
    }

    if (resposta.status === 204) {
        return null;
    }

    return resposta.json();
}