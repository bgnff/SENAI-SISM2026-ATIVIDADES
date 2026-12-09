const nota = 7.5;
const frequencia = 80;

//if testa uma condição, se for verdadeira executa o bloco de código dentro das chaves.
if (nota > 7 ) {

    console.log("Aprovado!");
} else if (nota > 5 ) {
    console.log("Recuperação!");
} else {
    console.log("Reprovado!");
}

// Comparações: > < >= <= === (igual) !== (diferente)
// Use === para comparar valores iguais. Um único = guarda valor!
// && significa E (as duas precisam ser verdadeiras).
// || significa OU (basta uma ser verdadeira).

console.log(nota >= 7 && frequencia >= 75); // true