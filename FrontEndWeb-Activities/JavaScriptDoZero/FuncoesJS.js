
//function cria uma função com nome.
// (nome) entre parênteses é um parâmetro: o dado que ela recebe.


function saudar(nome) {
    return "Oi, " + nome + "!";
}

// mesma função, outro dado. (nome) é o parâmetro, "Lia" é o argumento.
console.log(saudar("Lia")); // retorna: Oi, Lia
console.log(saudar("Brayan")); // retorna: Oi, Brayan

// arrow function: um jeito mais curto de escrever. 

const dobro = (n) => n * 2; // => é a sintaxe de uma arrow function. n * 2 é o retorno da função.
console.log(dobro(21)); // retorna: 42 

// Uma função pode ter vários parâmetros.
function media(a,b) {
    return (a + b) / 2;
}
console.log(media(6, 9)); // retorna: 7.5