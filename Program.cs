using System;
using System.Collections.Generic;
using System.Linq;

class ProgramaVacunacion
{
    static void Main()
    {
        // Conjunto de 500 ciudadanos
        HashSet<string> todos = new HashSet<string>();
        for (int i = 1; i <= 500; i++)
        {
            todos.Add("Ciudadano" + i);
        }

        // Conjunto de vacunados con Pfizer (75 primeros)
        HashSet<string> pfizer = new HashSet<string>();
        for (int i = 1; i <= 75; i++)
        {
            pfizer.Add("Ciudadano" + i);
        }

        // Conjunto de vacunados con AstraZeneca (ciudadanos del 50 al 124)
        HashSet<string> astra = new HashSet<string>();
        for (int i = 50; i <= 124; i++)
        {
            astra.Add("Ciudadano" + i);
        }

        // a) No vacunados = todos - (pfizer U astra)
        HashSet<string> noVacunados = new HashSet<string>(todos);
        noVacunados.ExceptWith(pfizer);
        noVacunados.ExceptWith(astra);

        // b) Ambas dosis = pfizer ∩ astra
        HashSet<string> ambasDosis = new HashSet<string>(pfizer);
        ambasDosis.IntersectWith(astra);

        // c) Solo Pfizer = pfizer - astra
        HashSet<string> soloPfizer = new HashSet<string>(pfizer);
        soloPfizer.ExceptWith(astra);

        // d) Solo AstraZeneca = astra - pfizer
        HashSet<string> soloAstra = new HashSet<string>(astra);
        soloAstra.ExceptWith(pfizer);

        // Mostrar resultados con formato más claro
        Console.WriteLine("=== Resultados de la campaña de vacunación COVID-19 ===\n");
        Console.WriteLine($"Total ciudadanos: {todos.Count}");
        Console.WriteLine($"Vacunados Pfizer: {pfizer.Count}");
        Console.WriteLine($"Vacunados AstraZeneca: {astra.Count}\n");

        Console.WriteLine($"No vacunados: {noVacunados.Count}");
        Console.WriteLine($"Ambas dosis: {ambasDosis.Count}");
        Console.WriteLine($"Solo Pfizer: {soloPfizer.Count}");
        Console.WriteLine($"Solo AstraZeneca: {soloAstra.Count}");
    }
}
