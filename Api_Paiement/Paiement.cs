namespace Api_Paiement
{
    public class Paiement
    {
        public int id { get; set; }
        public double montant { get; set; }
        public string unitMon { get; set; } = string.Empty;
        public string motif { get; set; }=string.Empty;
        public DateTime datPaie { get; set; }= DateTime.Now;
        public string nom { get; set; } = string.Empty;
        public string postn { get; set; } = string.Empty;
        public string pren { get; set; } = string.Empty;
    }
}
