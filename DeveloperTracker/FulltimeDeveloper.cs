namespace DeveloperTracker
{
    // INHERITANCE: FulltimeDeveloper mewarisi Developer.
    public class FulltimeDeveloper : Developer
    {
        private const decimal GAJI_DASAR = 5000000;

        public override int HitungSkor()
        {
            return Math.Max(0, 10 * Fitur - 5 * Bug);
        }

        public override decimal HitungTotalGaji()
        {
            return GAJI_DASAR + 20000 * HitungSkor();
        }

    }
}
