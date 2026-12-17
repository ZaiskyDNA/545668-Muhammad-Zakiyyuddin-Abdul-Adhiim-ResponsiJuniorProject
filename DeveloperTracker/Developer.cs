using System.Globalization;

namespace DeveloperTracker
{
    // ABSTRAKSI : class abstrak, tidak bisa di-new. Aturan hitung diserahkan ke class turunan.
    // ENKAPSULASI: field private, diakses lewat property public.
    public abstract class Developer
    {
        private string id = "";
        private string nama = "";
        private string proyek = "";
        private string status = "";
        private int fitur;
        private int bug;

        public string Id { get { return id; } set { id = value; } }
        public string Nama { get { return nama; } set { nama = value; } }
        public string Proyek { get { return proyek; } set { proyek = value; } }
        public string Status { get { return status; } set { status = value; } }
        public int Fitur { get { return fitur; } set { fitur = value; } }
        public int Bug { get { return bug; } set { bug = value; } }

        // POLIMORFISME: tiap jenis developer punya aturan hitung sendiri (di-override di class turunan).
        public abstract int HitungSkor();
        public abstract decimal HitungTotalGaji();


        // Factory: membuat objek turunan yang sesuai dengan status kontrak.
        public static Developer Create(string id, string nama, string proyek, string status, int fitur, int bug)
        {
            Developer d = status.Equals("Freelance", StringComparison.OrdinalIgnoreCase)
                ? new FreelanceDeveloper()
                : new FulltimeDeveloper();

            d.Id = id;
            d.Nama = nama;
            d.Proyek = proyek;
            d.Status = status;
            d.Fitur = fitur;
            d.Bug = bug;
            return d;
        }

        public static string Rupiah(decimal nilai)
        {
            return string.Format(new CultureInfo("id-ID"), "Rp {0:N0}", nilai);
        }
    }
}
