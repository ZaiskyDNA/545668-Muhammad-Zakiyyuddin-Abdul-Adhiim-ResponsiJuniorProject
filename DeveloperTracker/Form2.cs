using QRCoder;

namespace DeveloperTracker
{
    public partial class Form2 : Form
    {
        private Developer developer;

        public Form2(Developer _developer)
        {
            InitializeComponent();
            developer = _developer;
            this.Load += new EventHandler(Form2_Load);
        }

        private void GenerateQR(string isi, out Bitmap bitmap)
        {
            using QRCodeGenerator qrGen = new QRCodeGenerator();
            using QRCodeData qrData = qrGen.CreateQrCode(isi, QRCodeGenerator.ECCLevel.Q);
            using QRCode qrCode = new QRCode(qrData);
            bitmap = qrCode.GetGraphic(7);
        }

        private void Form2_Load(object? sender, EventArgs e)
        {
            lblNama.Text = developer.Nama;
            lblDetail.Text =
                $"{developer.Proyek} | {developer.Status}\n" +
                $"(Skor {developer.HitungSkor()})\n" +
                $"Total Gaji: {Developer.Rupiah(developer.HitungTotalGaji())}";

            // Isi QR: data lengkap developer.
            string isiQr =
                $"ID: {developer.Id}\n" +
                $"Nama: {developer.Nama}\n" +
                $"Proyek: {developer.Proyek}\n" +
                $"Status: {developer.Status}";

            Bitmap qr;
            GenerateQR(isiQr, out qr);
            pbQr.BackgroundImage = qr;
        }
    }
}
