namespace DeveloperTracker
{
    // INHERITANCE: FreelanceDeveloper mewarisi Developer.
    public class FreelanceDeveloper : Developer
    {
        private const decimal GAJI_PER_FITUR = 300000;

        public override int HitungSkor()
        {
            return Math.Max(0, 100 * (1- (2 * Bug)/(3 * Fitur)));
        }

        // Gaji pokok = gaji per fitur * jumlah fitur. Tidak ada bonus/potongan.

        public override decimal HitungTotalGaji()
        {
            if (HitungSkor() < 50)
                return 250000 * Fitur;
            if ( 50 <= HitungSkor() && HitungSkor() < 80)
                return 400000 * Fitur;
            if (80 <= HitungSkor())
                return 500000 * Fitur;
            return 0;
        }

    }
}
