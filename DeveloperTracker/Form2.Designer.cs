namespace DeveloperTracker
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblNama = new Label();
            lblDetail = new Label();
            pbQr = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbQr).BeginInit();
            SuspendLayout();
            //
            // lblNama
            //
            lblNama.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNama.Location = new Point(12, 9);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(260, 30);
            lblNama.TabIndex = 0;
            lblNama.Text = "Nama";
            lblNama.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pbQr
            //
            pbQr.BackgroundImageLayout = ImageLayout.Zoom;
            pbQr.Location = new Point(12, 50);
            pbQr.Name = "pbQr";
            pbQr.Size = new Size(260, 260);
            pbQr.TabIndex = 1;
            pbQr.TabStop = false;
            //
            // lblDetail
            //
            lblDetail.Location = new Point(12, 320);
            lblDetail.Name = "lblDetail";
            lblDetail.Size = new Size(260, 60);
            lblDetail.TabIndex = 2;
            lblDetail.Text = "Detail";
            lblDetail.TextAlign = ContentAlignment.TopCenter;
            //
            // Form2
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(284, 392);
            Controls.Add(lblDetail);
            Controls.Add(pbQr);
            Controls.Add(lblNama);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterParent;
            Text = "QR Developer";
            ((System.ComponentModel.ISupportInitialize)pbQr).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblNama;
        private Label lblDetail;
        private PictureBox pbQr;
    }
}
