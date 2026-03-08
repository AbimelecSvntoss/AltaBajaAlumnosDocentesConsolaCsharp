using AltaBajaAlumnosDocentesC_;
using System;
using System.Collections.Generic;
using System.IO;

public class Archivos
{
    public static void GuardarDocentes(List<Docente> docentes, string rutaArchivo)
    {
        using (StreamWriter writer = new StreamWriter(rutaArchivo))
        {
            foreach (Docente docente in docentes)
                writer.WriteLine(docente.ToString());
        }
    }

    public static List<Docente> ImportarDocentes(string rutaArchivo)
    {
        List<Docente> docentes = new List<Docente>();
        if (File.Exists(rutaArchivo))
        {
            using (StreamReader reader = new StreamReader(rutaArchivo))
            {
                while (!reader.EndOfStream)
                {
                    string linea = reader.ReadLine();
                    // Formato: "ID: 1, Nombre: Juan, Apellidos: Pérez, Teléfono: 123, Especialidad: Mat, Materia: Álgebra"
                    string[] partes = linea.Split(new string[] { ", " }, StringSplitOptions.None);
                    if (partes.Length >= 6)
                    {
                        int id = Convert.ToInt32(partes[0].Replace("ID: ", ""));
                        string nombre = partes[1].Replace("Nombre: ", "");
                        string apellidos = partes[2].Replace("Apellidos: ", "");
                        string telefono = partes[3].Replace("Teléfono: ", "");
                        string especialidad = partes[4].Replace("Especialidad: ", "");
                        string materia = partes[5].Replace("Materia: ", "");
                        docentes.Add(new Docente(nombre, id, apellidos, telefono, especialidad, materia));
                    }
                }
            }
        }
        return docentes;
    }

    public static void GuardarAlumnos(List<Alumno> alumnos, string rutaArchivo)
    {
        using (StreamWriter writer = new StreamWriter(rutaArchivo))
        {
            foreach (Alumno alumno in alumnos)
                writer.WriteLine(alumno.ToString());
        }
    }

    public static List<Alumno> ImportarAlumnos(string rutaArchivo)
    {
        List<Alumno> alumnos = new List<Alumno>();
        if (File.Exists(rutaArchivo))
        {
            using (StreamReader reader = new StreamReader(rutaArchivo))
            {
                while (!reader.EndOfStream)
                {
                    string linea = reader.ReadLine();
                    // Formato: "ID: 1, Nombre: Juan, Apellidos: Pérez, Teléfono: 123, Especialidad: Ing, Matrícula: 2021"
                    string[] partes = linea.Split(new string[] { ", " }, StringSplitOptions.None);
                    if (partes.Length >= 6)
                    {
                        int id = Convert.ToInt32(partes[0].Replace("ID: ", ""));
                        string nombre = partes[1].Replace("Nombre: ", "");
                        string apellidos = partes[2].Replace("Apellidos: ", "");
                        string telefono = partes[3].Replace("Teléfono: ", "");
                        string especialidad = partes[4].Replace("Especialidad: ", "");
                        string matricula = partes[5].Replace("Matrícula: ", "");
                        alumnos.Add(new Alumno(nombre, id, apellidos, telefono, especialidad, matricula));
                    }
                }
            }
        }
        return alumnos;
    }
}