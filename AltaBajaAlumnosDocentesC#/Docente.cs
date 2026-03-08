using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AltaBajaAlumnosDocentesC_
{
    public class Docente : Persona
    {
        public string Especialidad { get; set; }
        public string Materia { get; set; }

        public Docente() { }

        public Docente(string nombre, int id, string apellidos, string telefono, string especialidad, string materia)
            : base(nombre, id, apellidos, telefono)
        {
            this.Especialidad = especialidad;
            this.Materia = materia;
        }

        // Formato: "ID: 1, Nombre: Juan, Apellidos: Pérez, Teléfono: 123, Especialidad: Mat, Materia: Álgebra"
        public override string ToString()
        {
            return $"{base.ToString()}, Especialidad: {Especialidad}, Materia: {Materia}";
        }
    }
}