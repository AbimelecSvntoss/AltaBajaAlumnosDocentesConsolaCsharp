using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AltaBajaAlumnosDocentesC_
{
    public class Persona
    {
        public string Nombre { get; set; }
        public int Id { get; set; }
        public string Apellidos { get; set; }
        public string Telefono { get; set; }

        // Constructor vacío necesario para instanciar sin parámetros
        public Persona() { }

        public Persona(string nombre, int id, string apellidos, string telefono)
        {
            this.Nombre = nombre;
            this.Id = id;
            this.Apellidos = apellidos;
            this.Telefono = telefono;
        }

        // Formato compatible con Archivos.cs para guardar/importar correctamente
        public override string ToString()
        {
            return $"ID: {Id}, Nombre: {Nombre}, Apellidos: {Apellidos}, Teléfono: {Telefono}";
        }
    }
}