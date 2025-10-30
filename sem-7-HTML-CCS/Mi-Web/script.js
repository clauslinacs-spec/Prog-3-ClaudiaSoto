alert("¡Bienvenido a mi página web!");

const nombre = document.getElementById("nombre").value;
  const email = document.getElementById("email").value;
  const mensaje = document.getElementById("mensaje").value;

  alert


function cambiarTexto() {
  document.querySelector("h1").innerText = "¡Hola, soy Claudia y amo programar!";
  document.getElementById("formulario-contacto").addEventListener("submit", function(event) {
  event.preventDefault(); // Evita que se recargue la página

  const nombre = document.getElementById("nombre").value;
  const email = document.getElementById("email").value;
  const mensaje = document.getElementById("mensaje").value;

  alert(`Gracias por tu mensaje, ${nombre}. Te responderé pronto a ${email}.`);

  document.getElementById("respuesta").innerText = `¡Gracias por tu mensaje, ${nombre}! Te responderé pronto a ${email}.`;
});
}