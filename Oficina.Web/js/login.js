const formulario = document.getElementById("form-login");
const mensagemErro = document.getElementById("mensagem-erro");

if (obterToken()) {
    window.location.href = "veiculos.html";
}

formulario.addEventListener("submit", async (evento) => {
    evento.preventDefault();
    mensagemErro.textContent = "";

    const email = document.getElementById("email").value;
    const senha = document.getElementById("senha").value;

    try {
        const resposta = await chamarApi("/auth/login", {
            method: "POST",
            body: JSON.stringify({ email, senha })
        });

        localStorage.setItem("token", resposta.token);
        localStorage.setItem("usuario", JSON.stringify({ nome: resposta.nome, perfis: resposta.perfis }));

        window.location.href = "veiculos.html";
    } catch (erro) {
        mensagemErro.textContent = erro.message;
    }
});