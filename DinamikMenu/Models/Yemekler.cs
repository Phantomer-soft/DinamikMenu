namespace DinamikMenu.Models
{
    public class Yemekler
    {
        public int Id { get; set; }
        public String YemekAdi { get; set; }
        public String Resimlink { get; set; }
        public decimal Fiyat { get; set; }

        public List<YemekTarif>? YemekTarifler { get; set; } //SORU İŞARETİ NULL OLAMAZ DEMEK 
    }
}
