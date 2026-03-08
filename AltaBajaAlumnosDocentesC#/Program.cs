using AltaBajaAlumnosDocentesC_;
using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        List<Docente> docentes = new List<Docente>();
        List<Alumno> alumnos = new List<Alumno>();

        if (File.Exists("docentes.txt"))
            docentes = Archivos.ImportarDocentes("docentes.txt");

        if (File.Exists("alumnos.txt"))
            alumnos = Archivos.ImportarAlumnos("alumnos.txt");

        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine("1. Gestionar Docentes");
            Console.WriteLine("2. Gestionar Alumnos");
            Console.WriteLine("3. Salir");
            Console.Write("Ingrese su opción: ");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("Gestión de Docentes");
                    Console.WriteLine("1. Agregar Docente");
                    Console.WriteLine("2. Editar Docente");
                    Console.WriteLine("3. Eliminar Docente");
                    Console.WriteLine("4. Mostrar Docentes");
                    Console.WriteLine("5. Almacenar en Archivo");
                    Console.Write("Ingrese su opción: ");
                    int opcionDocente = Convert.ToInt32(Console.ReadLine());

                    switch (opcionDocente)
                    {
                        case 1:
                            Console.Clear();
                            Console.WriteLine("Agregar Docente");
                            Docente nuevoDocente = new Docente();
                            Console.Write("Ingrese el ID del docente: ");
                            nuevoDocente.Id = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Ingrese el nombre del docente: ");
                            nuevoDocente.Nombre = Console.ReadLine();
                            Console.Write("Ingrese los apellidos del docente: ");
                            nuevoDocente.Apellidos = Console.ReadLine();
                            Console.Write("Ingrese el teléfono del docente: ");
                            nuevoDocente.Telefono = Console.ReadLine();
                            Console.Write("Ingrese la especialidad del docente: ");
                            nuevoDocente.Especialidad = Console.ReadLine();
                            Console.Write("Ingrese la materia del docente: ");
                            nuevoDocente.Materia = Console.ReadLine();
                            docentes.Add(nuevoDocente);
                            Console.WriteLine("Docente agregado.");
                            Console.WriteLine("Pulsa una tecla para continuar ...");
                            Console.ReadKey();
                            break;

                        case 2:
                            Console.Clear();
                            Console.WriteLine("Editar Docente");
                            Console.Write("Ingrese el ID del docente a editar: ");
                            int idEditarD = Convert.ToInt32(Console.ReadLine());
                            Docente docenteEditar = docentes.Find(d => d.Id == idEditarD);
                            if (docenteEditar != null)
                            {
                                Console.Write("Ingrese el nuevo nombre del docente: ");
                                docenteEditar.Nombre = Console.ReadLine();
                                Console.Write("Ingrese los nuevos apellidos del docente: ");
                                docenteEditar.Apellidos = Console.ReadLine();
                                Console.Write("Ingrese el nuevo teléfono del docente: ");
                                docenteEditar.Telefono = Console.ReadLine();
                                Console.Write("Ingrese la nueva especialidad del docente: ");
                                docenteEditar.Especialidad = Console.ReadLine();
                                Console.Write("Ingrese la nueva materia del docente: ");
                                docenteEditar.Materia = Console.ReadLine();
                                Console.WriteLine("Docente actualizado.");
                            }
                            else
                                Console.WriteLine("Docente no encontrado.");
                            Console.WriteLine("Pulsa una tecla para continuar ...");
                            Console.ReadKey();
                            break;

                        case 3:
                            Console.Clear();
                            Console.WriteLine("Eliminar Docente");
                            Console.Write("Ingrese el ID del docente a eliminar: ");
                            int idEliminarD = Convert.ToInt32(Console.ReadLine());
                            Docente docenteEliminar = docentes.Find(d => d.Id == idEliminarD);
                            if (docenteEliminar != null)
                            {
                                docentes.Remove(docenteEliminar);
                                Console.WriteLine("Docente eliminado.");
                            }
                            else
                                Console.WriteLine("Docente no encontrado.");
                            Console.WriteLine("Pulsa una tecla para continuar ...");
                            Console.ReadKey();
                            break;

                        case 4:
                            Console.Clear();
                            Console.WriteLine("Mostrar Docentes");
                            foreach (Docente d in docentes)
                                Console.WriteLine(d.ToString());
                            Console.WriteLine("Pulsa una tecla para continuar ...");
                            Console.ReadKey();
                            break;

                        case 5:
                            Console.Clear();
                            Archivos.GuardarDocentes(docentes, "docentes.txt");
                            Console.WriteLine("Docentes almacenados en el archivo 'docentes.txt'.");
                            Console.WriteLine("Pulsa una tecla para continuar ...");
                            Console.ReadKey();
                            break;

                        default:
                            Console.WriteLine("Opción no válida.");
                            Console.ReadKey();
                            break;
                    }
                    break;

                case 2:
                    Console.Clear();
                    Console.WriteLine("Gestión de Alumnos");
                    Console.WriteLine("1. Agregar Alumno");
                    Console.WriteLine("2. Editar Alumno");
                    Console.WriteLine("3. Eliminar Alumno");
                    Console.WriteLine("4. Mostrar Alumnos");
                    Console.WriteLine("5. Almacenar en Archivo");
                    Console.Write("Ingrese su opción: ");
                    int opcionAlumno = Convert.ToInt32(Console.ReadLine());

                    switch (opcionAlumno)
                    {
                        case 1:
                            Console.Clear();
                            Console.WriteLine("Agregar Alumno");
                            Alumno nuevoAlumno = new Alumno();
                            Console.Write("Ingrese el ID del alumno: ");
                            nuevoAlumno.Id = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Ingrese el nombre del alumno: ");
                            nuevoAlumno.Nombre = Console.ReadLine();
                            Console.Write("Ingrese los apellidos del alumno: ");
                            nuevoAlumno.Apellidos = Console.ReadLine();
                            Console.Write("Ingrese el teléfono del alumno: ");
                            nuevoAlumno.Telefono = Console.ReadLine();
                            Console.Write("Ingrese la especialidad del alumno: ");
                            nuevoAlumno.Especialidad = Console.ReadLine();
                            Console.Write("Ingrese la matrícula del alumno: ");
                            nuevoAlumno.Matricula = Console.ReadLine();
                            alumnos.Add(nuevoAlumno);
                            Console.WriteLine("Alumno agregado.");
                            Console.WriteLine("Pulsa una tecla para continuar ...");
                            Console.ReadKey();
                            break;

                        case 2:
                            Console.Clear();
                            Console.WriteLine("Editar Alumno");
                            Console.Write("Ingrese el ID del alumno a editar: ");
                            int idEditarA = Convert.ToInt32(Console.ReadLine());
                            Alumno alumnoEditar = alumnos.Find(a => a.Id == idEditarA);
                            if (alumnoEditar != null)
                            {
                                Console.Write("Ingrese el nuevo nombre del alumno: ");
                                alumnoEditar.Nombre = Console.ReadLine();
                                Console.Write("Ingrese los nuevos apellidos del alumno: ");
                                alumnoEditar.Apellidos = Console.ReadLine();
                                Console.Write("Ingrese el nuevo teléfono del alumno: ");
                                alumnoEditar.Telefono = Console.ReadLine();
                                Console.Write("Ingrese la nueva especialidad del alumno: ");
                                alumnoEditar.Especialidad = Console.ReadLine();
                                Console.Write("Ingrese la nueva matrícula del alumno: ");
                                alumnoEditar.Matricula = Console.ReadLine();
                                Console.WriteLine("Alumno actualizado.");
                            }
                            else
                                Console.WriteLine("Alumno no encontrado.");
                            Console.WriteLine("Pulsa una tecla para continuar ...");
                            Console.ReadKey();
                            break;

                        case 3:
                            Console.Clear();
                            Console.WriteLine("Eliminar Alumno (dar de baja)");
                            Console.Write("Ingrese el ID del alumno a eliminar: ");
                            int idEliminarA = Convert.ToInt32(Console.ReadLine());
                            Alumno alumnoEliminar = alumnos.Find(a => a.Id == idEliminarA);
                            if (alumnoEliminar != null)
                            {
                                alumnos.Remove(alumnoEliminar);
                                Console.WriteLine("Alumno eliminado.");
                            }
                            else
                                Console.WriteLine("Alumno no encontrado.");
                            Console.WriteLine("Pulsa una tecla para continuar ...");
                            Console.ReadKey();
                            break;

                        case 4:
                            Console.Clear();
                            Console.WriteLine("Mostrar Alumnos");
                            foreach (Alumno a in alumnos)
                                Console.WriteLine(a.ToString());
                            Console.WriteLine("Pulsa una tecla para continuar ...");
                            Console.ReadKey();
                            break;

                        case 5:
                            Console.Clear();
                            Archivos.GuardarAlumnos(alumnos, "alumnos.txt");
                            Console.WriteLine("Alumnos almacenados en el archivo 'alumnos.txt'.");
                            Console.WriteLine("Pulsa una tecla para continuar ...");
                            Console.ReadKey();
                            break;

                        default:
                            Console.WriteLine("Opción no válida.");
                            Console.ReadKey();
                            break;
                    }
                    break;

                case 3:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción no válida. Por favor, seleccione una opción válida.");
                    Console.ReadKey();
                    break;
            }
        } while (opcion != 3);
    }
}