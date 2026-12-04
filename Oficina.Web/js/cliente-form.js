if (!obterToken()) {
    window.location.href = "index.html";
}

const formulario = document.getElementById("form-cliente");
const mensagemErro = document.getElementById("mensagem-erro");

const parametros = new URLSearchParams(window.location.search);
const idCliente = parametros.get("id");
const ehEdicao = idCliente !== null;

function formatarCpf(cpf) {
    return cpf.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, "$1.$2.$3-$4");
}

async function carregarCliente() {
    const cliente = await chamarApi(`/clientes/${encodeURIComponent(idCliente)}`);

    document.getElementById("nome").value = cliente.nome;
    document.getElementById("cpf").value = formatarCpf(cliente.cpf);
    document.getElementById("telefone").value = cliente.telefone;
    document.getElementById("email").value = cliente.email;
}

async function iniciar() {
    if (!ehEdicao) {
        return;
    }

    document.getElementById("titulo").textContent = "Editar cliente";
    document.title = "Oficina - Editar cliente";

    try {
        await carregarCliente();
    } catch (erro) {
        mensagemErro.textContent = erro.message;
    }
}

formulario.addEventListener("submit", async (evento) => {
    evento.preventDefault();
    mensagemErro.textContent = "";

    const cliente = {
        nome: document.getElementById("nome").value,
        cpf: document.getElementById("cpf").value,
        telefone: document.getElementById("telefone").value,
        email: document.getElementById("email").value
    };

    try {
        if (ehEdicao) {
            await chamarApi(`/clientes/${encodeURIComponent(idCliente)}`, {
                method: "PUT",
                body: JSON.stringify(cliente)
            });
        } else {
            await chamarApi("/clientes", {
                method: "POST",
                body: JSON.stringify(cliente)
            });
        }

        window.location.href = "clientes.html";
    } catch (erro) {
        mensagemErro.textContent = erro.message;
    }
});

iniciar();