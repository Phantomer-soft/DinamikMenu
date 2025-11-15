namespace DinamikMenu.Models
{
    public class YemekTarif
    {
        public int YemekId { get; set; }
        public Yemekler Yemek { get; set; }
        public int TarifId { get; set; }
        public Tarif Tarif { get; set; }

    }
}
