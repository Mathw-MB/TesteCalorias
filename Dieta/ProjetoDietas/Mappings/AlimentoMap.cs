using CsvHelper.Configuration;
using ProjetoDietas.Models;

public sealed class AlimentoMap : ClassMap<Alimento>
{
    public AlimentoMap()
    {
        Map(a => a.Nome).Name("Descrição dos alimentos");
        Map(a => a.Categoria).Name("Categoria do alimento");
        Map(a => a.EnergiaKcal).Name("Energia..kcal.");
        Map(a => a.Proteina).Name("Proteína..g.");
        Map(a => a.Lipideos).Name("Lipídeos..g.");
        Map(a => a.Carboidratos).Name("Carboidrato..g.");
        Map(a => a.FibraAlimentar).Name("Fibra.Alimentar..g.");
        Map(a => a.Sodio).Name("Sódio..mg.");
    }
}

