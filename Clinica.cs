using System;

// Estructura (Datos Modificables)
public struct Paciente
{
    public string Cedula { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
}

// Registro (Datos Inmutables)
public record Turno(int Id, DateTime Fecha, string Estado);

// Clase (POO)
public class Clinica
{
    // Lista de médicos
    private string[] medicos;

    // Agenda (Matriz: Médicos x Días)
    private Turno[,] agenda;

    public Clinica(int numMedicos, int numDias)
    {
        medicos = new string[numMedicos];
        agenda = new Turno[numMedicos, numDias];
    }

    public void RegistrarMedico(int indice, string nombre)
    {
        medicos[indice] = nombre;
    }

    public void AgendarTurno(int medico, int dia, Turno turno)
    {
        agenda[medico, dia] = turno;
    }

    public void ConsultarTurno(int medico, int dia)
    {
        if (agenda[medico, dia] == null)
        {
            Console.WriteLine($"[Sin turno] Médico: {medicos[medico]} | Día: {dia}");
            return;
        }

        Turno turno = agenda[medico, dia];
        Console.WriteLine(
            $"[Turno] Médico: {medicos[medico]} | Día: {dia} | " +
            $"ID: {turno.Id} | Fecha: {turno.Fecha:dd/MM/yyyy} | Estado: {turno.Estado}"
        );
    }

    public void VisualizarAgenda()
    {
        for (int i = 0; i < medicos.Length; i++)
        {
            Console.WriteLine($"Médico: {medicos[i]}");
            for (int j = 0; j < agenda.GetLength(1); j++)
            {
                Turno? turno = agenda[i, j];
                if (turno == null)
                {
                    Console.WriteLine($"  Día {j}: Libre");
                }
                else
                {
                    Console.WriteLine(
                        $"  Día {j}: ID={turno.Id} | {turno.Fecha:dd/MM/yyyy} | {turno.Estado}"
                    );
                }
            }
        }
    }
}