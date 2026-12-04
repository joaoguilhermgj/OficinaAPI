if (!obterToken()) {
    window.location.href = "index.html";
}

const formulario = document.getElementById("form-veiculo");
const selectCliente = document.getElementById("cliente");
const mensagemErro = document.getElementById("mensagem-erro");

async function carregarClientes() {
    try {
        const clientes = await chamarApi("/clientes");

        for (const cliente of clientes) {
            const opcao = document.createElement("option");
            opcao.value = cliente.id;
            opcao.textContent = cliente.nome;
            selectCliente.appendChild(opcao);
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
        await chamarApi("/veiculos", {
            method: "POST",
            body: JSON.stringify(veiculo)
        });

        window.location.href = "veiculos.html";
    } catch (erro) {
        mensagemErro.textContent = erro.message;
    }
});

carregarClientes();