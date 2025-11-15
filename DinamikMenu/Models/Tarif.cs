namespace DinamikMenu.Models
{
    public class Tarif
    {
        public int Id { get; set; }
        public String Yapilis { get; set; }

        public List<YemekTarif>? YemekTarifler { get; set; }

    }
}
