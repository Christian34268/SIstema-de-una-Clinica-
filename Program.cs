using System;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("=== CLÍNICA ===");

        Clinica clinica = new Clinica(2, 3);

        clinica.RegistrarMedico(0, "Dr. Pérez");
        clinica.RegistrarMedico(1, "Dra. Gómez");

        clinica.AgendarTurno(
            0,
            1,
            new Turno(1, new DateTime(2026, 6, 18), "Asignado")
        );

        Console.WriteLine("\n=== CONSULTA DE TURNO ===");
        clinica.ConsultarTurno(0, 1);

        Console.WriteLine("\n=== AGENDA COMPLETA ===");
        clinica.VisualizarAgenda();
    }
}
