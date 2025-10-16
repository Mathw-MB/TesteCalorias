using System;

namespace ProjetoDietas.Models;

public class Alimento
{
    public int Id { get; set; } 
    public string? Nome { get; set; }
    public string? Categoria { get; set; }
    public double EnergiaKcal { get; set; }
    public double Proteina { get; set; }
    public double Lipideos { get; set; }
    public double Carboidratos { get; set; }
    public double FibraAlimentar { get; set; }
    public double Sodio { get; set; }
}

