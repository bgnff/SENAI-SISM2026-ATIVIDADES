// "palco" é uma caixa desta página onde você pode mexer.
// criamos um botão com JavaScript:

const botao = document.createElement("button");
botao.innerText = "Clique em mim"; // texto do botão
palco.appendChild(botao); // adiciona o botão no palco

// Evento: reação a uma ação do usuário. Aqui, o clique
let cliques = 0 // variável para contar os cliques
botao.addEventListener("click", () => { 
    cliques ++; // soma 1 a cada clique
    botao.textContent = "Cliques" + cliques; // muda o texto do botão
    // muda a cor de fundo do palco a cada clique
    palco.style.background = cliques % 2 ? "#FFD84D" : "#ffffff";
});

// Desafio: faça o fundo mudar para outra cor.