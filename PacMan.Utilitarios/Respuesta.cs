using System;
using System.Collections.Generic;
using System.Text;

namespace PacMan.Utilitarios
{
    public class Respuesta<T>
    {
        public bool Estado { get; set; }

        public string Mensaje { get; set; } = string.Empty;

        public T? Datos { get; set; }
    }
}