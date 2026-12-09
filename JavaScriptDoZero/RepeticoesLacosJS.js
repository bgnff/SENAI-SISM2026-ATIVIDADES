// for repete código. Tem três partes: ínicio, conição e passo.
// let i = 1; começa a contar em 1
// i < 5 continua enquanto isso for verdadeiro
// i ++ soma 1 ao final de cada volta

for (let i = 1; i < 5; i++) {
    console.log("Volta número" + i);
}

// while repete enquanto a condição for verdadeira. 
let contagem = 3;
while (contagem > 0) {
    console.log("contagem " + contagem);
    contagem --; // diminui 1. Sem isso o laço nunca termina!
}
console.log("Já!");