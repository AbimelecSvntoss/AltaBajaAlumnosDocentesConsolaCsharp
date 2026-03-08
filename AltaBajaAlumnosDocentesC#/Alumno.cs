using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AltaBajaAlumnosDocentesC_
{
    public class Alumno : Persona
    {
        public string Especialidad { get; set; }
        public string Matricula { get; set; }

        public Alumno() { }

        public Alumno(string nombre, int id, string apellidos, string telefono, string especialidad, string matricula)
            : base(nombre, id, apellidos, telefono)
        {
            this.Especialidad = especialidad;
            this.Matricula = matricula;
        }

        // Formato: "ID: 1, Nombre: Juan, Apellidos: Pérez, Teléfono: 123, Especialidad: Ing, Matrícula: 2021"
        public override string ToString()
        {
            return $"{base.ToString()}, Especialidad: {Especialidad}, Matrícula: {Matricula}";
        }
    }
}