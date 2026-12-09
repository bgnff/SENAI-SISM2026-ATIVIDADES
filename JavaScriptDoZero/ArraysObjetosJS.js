//Array: lista de itens. A contagem começa no 0
const frutas = ["maçã", "banana", "uva" ];
console.log(frutas[0]); // maçâ
cosole.log(frutas.length); // 3
console.log(frutas.push("laranja")); // adiciona item no final da lista

// forEach roda uma função para cada item do array.
frutas.forEach((f) => console.log("Fruta: " + f));

//map cria um NOVO array, transformando cada item.
const numeros = [1, 2, 3];
console.log(numeros.map((n) => n * 10)); // retorna: [10, 20, 30]

// Objeto: dados com nome (chave: valor).
const aluno = { nome: "Brayan", idade: 18 };
console.log(aluno.nome); // retorno: Brayan
aluno.idade = 19; // muda o valor da chave idade
console.log(aluno);