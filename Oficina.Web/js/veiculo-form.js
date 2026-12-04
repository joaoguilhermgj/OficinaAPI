if (!obterToken()) {
    window.location.href = "index.html";
}

const formulario = document.getElementById("form-veiculo");
const selectCliente = document.getElementById("cliente");
const mensagemErro = document.getElementById("mensagem-erro");

const parametros = new URLSearchParams(window.location.search);
const idVeiculo = parametros.get("id");
const ehEdicao = idVeiculo !== null;

async function carregarClientes() {
    const clientes = await chamarApi("/clientes");

    for (const cliente of clientes) {
        const opcao = document.createElement("option");
        opcao.value = cliente.id;
        opcao.textContent = cliente.nome;
        selectCliente.appendChild(opcao);
    }
}

async function carregarVeiculo() {
    const veiculo = await chamarApi(`/veiculos/${encodeURIComponent(idVeiculo)}`);

    document.getElementById("placa").value = veiculo.placa;
    document.getElementById("marca").value = veiculo.marca;
    document.getElementById("modelo").value = veiculo.modelo;
    document.getElementById("ano").value = veiculo.ano;
    document.getElementById("cor").value = veiculo.cor;
    document.getElementById("quilometragem").value = veiculo.quilometragem;
    document.getElementById("tipo").value = veiculo.tipo;
    document.getElementById("status").value = veiculo.status;
    selectCliente.value = veiculo.clienteId;
}

async function iniciar() {
    if (ehEdicao) {
        document.getElementById("titulo").textContent = "Editar veículo";
        document.title = "Oficina - Editar veículo";
        document.getElementById("campo-status").hidden = false;
    }

    try {
        await carregarClientes();

        if (ehEdicao) {
            await carregarVeiculo();
        }
    } catch (erro) {
        mensagemErro.textContent = erro.message;
    }
}

formulario.addEventListener("submit", async (evento) => {
    evento.preventDefault();
    mensagemErro.textContent = "";

    const veiculo = {
        placa: document.getElementById("placa").value,
        marca: document.getElementById("marca").value,
        modelo: document.getElementById("modelo").value,
        ano: Number(document.getElementById("ano").value),
        cor: document.getElementById("cor").value,
        quilometragem: Number(document.getElementById("quilometragem").value),
        tipo: document.getElementById("tipo").value,
        clienteId: Number(selectCliente.value)
    };

    try {
        if (ehEdicao) {
            veiculo.status = document.getElementById("status").value;

            await chamarApi(`/veiculos/${encodeURIComponent(idVeiculo)}`, {
                method: "PUT",
                body: JSON.stringify(veiculo)
            });
        } else {
            await chamarApi("/veiculos", {
                method: "POST",
                body: JSON.stringify(veiculo)
            });
        }

        window.location.href = "veiculos.html";
    } catch (erro) {
        mensagemErro.textContent = erro.message;
    }
});

iniciar();