
namespace SchoolApp.Entity
{
    public class Note
    {
        public double Valeur { get; set; }

        public string Appreciation
        {
            get
            {
                if (Valeur >= 16) return "Excellent";
                if (Valeur >= 14) return "Très bien";
                if (Valeur >= 12) return "Bien";
                if (Valeur >= 10) return "Passable";
                return "Insuffisant";
            }
        }

        public override string ToString()
        {
            return $"{Valeur}/20 - {Appreciation}";
        }
    }
}
