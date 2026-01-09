Sistema de Restaurante Alexita 🔝🎉💫

Qué es esto---
Es un programa de consola hecho en C# para un restaurante. Básicamente simula cómo sería hacer un pedido en un restaurante, pero todo desde la terminal. Empezó como un proyecto simple y le fui agregando cosas hasta que quedó bastante completo.

Qué hace---
El programa te deja hacer pedidos de comida eligiendo entre diferentes opciones:

Te pregunta tu nombre y en qué sede quieres pedir
Puedes elegir entre varios tipos de comida: rápida, asiática, mexicana o tradicional paisa
También hay bebidas
Vas agregando lo que quieras al carrito
Al final te muestra cuánto te sale todo
Eliges cómo pagar y listo

Lo bueno es que si te equivocas escribiendo algo, el programa no se rompe. Te dice en que te quivosctete y te deja intentar de nuevo.

Cómo usarlo-----
Necesitas tener .NET instalado en tu computador. Si ya lo tienes:

Descarga o clona el proyecto
Abre la terminal en la carpeta del proyecto
Escribe dotnet run
Sigue las instrucciones que te va dando el programa

Cómo funciona------
Cuando lo ejecutas, el programa hace esto:

Te pide tu nombre
Te pregunta en qué sede quieres pedir (Medellín, Envigado, Sabaneta o Bello)
Te muestra un menú con las categorías de comida
Eliges lo que quieres y cuánto
Puedes seguir agregando más cosas
Cuando termines, ves tu carrito con todo lo que pediste
Te dice cuánto te sale en total
Confirmas si quieres seguir
Eliges cómo vas a pagar
Te da un mensaje de confirmación

Ejemplo rápido-----
Bienvenido > Escribe tu nombre > Eliges sede > Pides una hamburguesa 
> Pides 2 Coca Colas > Ves el total > Confirmas > Pagas con tarjeta > Listo

Cómo está hecho------
El código usa algunas cosas básicas de C#:

Clases: Hay una clase para los platos y otra para los items del carrito
Listas: Para guardar todos los platos que vas pidiendo
Switch-case: Para las opciones del menú
Try-catch: Para que no se rompa si escribes algo mal
Métodos: Para organizar mejor el código y no tener todo revuelto



Usé listas en vez de arrays porque no sabía cuántos platos iba a pedir alguien
Puse try-catch en todos los lugares donde el usuario escribe algo, porque siempre alguien se equivoca
Los precios están en pesos colombianos
Separé todo en métodos para que sea más fácil entender qué hace cada parte
