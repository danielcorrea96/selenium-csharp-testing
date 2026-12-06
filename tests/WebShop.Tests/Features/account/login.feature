# language: es
@account
Característica: Inicio de sesión
  Como cliente de la tienda
  Quiero que el login rechace credenciales incorrectas
  Para que nadie entre en mi cuenta sin mi contraseña

  @smoke
  Escenario: Iniciar sesión con un correo no registrado muestra un error
    Dado que el cliente está en la página de inicio de sesión
    Cuando inicia sesión con un correo que no está registrado
    Entonces ve el error "Your email or password is incorrect!"
