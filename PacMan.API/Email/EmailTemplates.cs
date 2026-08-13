namespace PacMan.API.Email
{
    namespace PacMan.API.Email
    {
        public static class EmailTemplates
        {
            public static string CorreoBienvenida(
                string nombre,
                string enlace)
            {
                return $@"
<!DOCTYPE html>

<html>

<head>

<meta charset='utf-8'>

</head>

<body style='font-family:Arial;background:#101826;color:white;padding:40px;'>

<div style='max-width:700px;margin:auto;background:#16213E;padding:40px;border-radius:15px;'>

<h1 style='color:#FFD54F;text-align:center;'>

🎮 Pac-Man CR

</h1>

<h2>

Hola {nombre}

</h2>

<p>

Gracias por registrarte en Pac-Man CR.

</p>

<p>

Para activar tu cuenta presiona el botón.

</p>

<p style='text-align:center;margin-top:40px;'>

<a href='{enlace}'
style='background:#2979FF;
padding:15px 35px;
border-radius:10px;
color:white;
text-decoration:none;
font-size:18px;'>

Verificar cuenta

</a>

</p>

<hr>

<p style='font-size:13px;color:#AAAAAA;'>

Si no realizaste este registro puedes ignorar este correo.

</p>

</div>

</body>

</html>";
            }

            public static string RecuperarPassword(
                string nombre,
                string enlace)
            {
                return $@"
<!DOCTYPE html>

<html>

<head>

<meta charset='utf-8'>

</head>

<body style='font-family:Arial;background:#101826;color:white;padding:40px;'>

<div style='max-width:700px;margin:auto;background:#16213E;padding:40px;border-radius:15px;'>

<h1 style='color:#FFD54F;text-align:center;'>

🔑 Recuperar contraseña

</h1>

<h2>

Hola {nombre}

</h2>

<p>

Recibimos una solicitud para cambiar tu contraseña.

</p>

<p>

Si fuiste tú, presiona el siguiente botón.

</p>

<p style='text-align:center;margin-top:40px;'>

<a href='{enlace}'
style='background:#00C853;
padding:15px 35px;
border-radius:10px;
color:white;
text-decoration:none;
font-size:18px;'>

Cambiar contraseña

</a>

</p>

<hr>

<p style='font-size:13px;color:#AAAAAA;'>

Si no solicitaste este cambio simplemente ignora este correo.

</p>

</div>

</body>

</html>";
            }
        }
    }
}
