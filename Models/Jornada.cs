namespace CQF_CRMdeSuporte.Models
{
    public class Jornada
    {
        public int Id { get; set; }
        public string Nome { get; set; }

	//SE ESSA MERDA N DE CERTO VOU ME JOGAR DA PONTE PARTE 5
        public List<Etapa> Etapas { get; set; } = new();
    }
}
