using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace Kasir
{
    public partial class Form1 : Form
    {
        // Harga menu (Rp)
        private readonly Dictionary<string, decimal> _makanan = new Dictionary<string, decimal>
        {
            ["Ayam Geprek Pedas Setan"] = 22000m,
            ["Nasi Goreng Spesial"] = 20000m,
            ["Rawon"] = 25000m,
            ["Mendoan Bakar"] = 12000m,
            ["Kentang Goreng"] = 10000m,
        };

        private readonly Dictionary<string, decimal> _minuman = new Dictionary<string, decimal>
        {
            ["Air Mineral"] = 5000m,
            ["Es Teh Manis"] = 6000m,
            ["Es Kopi Susu"] = 15000m,
            ["Es Coklat"] = 12000m,
            ["Es Matcha Latte"] = 18000m,
        };

        private readonly CultureInfo _id = new CultureInfo("id-ID");

        public Form1()
        {
            InitializeComponent();
            WireEvents();   // sambungkan event handler
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // isi combobox makanan & minuman
            cmbMakanan.Items.Clear();
            cmbMakanan.Items.AddRange(new List<string>(_makanan.Keys).ToArray());

            cmbMinuman.Items.Clear();
            cmbMinuman.Items.AddRange(new List<string>(_minuman.Keys).ToArray());

            // default nilai
            numMakanan.Minimum = 0; numMakanan.Maximum = 100;
            numMinuman.Minimum = 0; numMinuman.Maximum = 100;

            ResetForm();
        }

        private void WireEvents()
        {
            this.Load += Form1_Load;

            cmbMakanan.SelectedIndexChanged += (s, e) => { TampilkanHargaMakanan(); HitungSubtotalTotal(); };
            cmbMinuman.SelectedIndexChanged += (s, e) => { TampilkanHargaMinuman(); HitungSubtotalTotal(); };

            numMakanan.ValueChanged += (s, e) => HitungSubtotalTotal();
            numMinuman.ValueChanged += (s, e) => HitungSubtotalTotal();

            txtBayar.TextChanged += (s, e) => HitungKembalian();

            btnClear.Click += (s, e) => ResetForm();
            btnProcess.Click += (s, e) => ProsesStruk();
        }

        // === Helpers ===
        private void TampilkanHargaMakanan()
        {
            if (cmbMakanan.SelectedItem is string nama && _makanan.TryGetValue(nama, out var harga))
                txtHargaMakanan.Text = harga.ToString("C0", _id);  // format Rupiah
            else
                txtHargaMakanan.Text = "";
        }

        private void TampilkanHargaMinuman()
        {
            if (cmbMinuman.SelectedItem is string nama && _minuman.TryGetValue(nama, out var harga))
                txtHargaMinuman.Text = harga.ToString("C0", _id);
            else
                txtHargaMinuman.Text = "";
        }

        private decimal AmbilHarga(TextBox txtHarga)
        {
            if (decimal.TryParse(txtHarga.Text, NumberStyles.Currency, _id, out var val))
                return val;
            return 0m;
        }

        private void HitungSubtotalTotal()
        {
            // Subtotal makanan
            var hargaMakanan = (cmbMakanan.SelectedItem is string nmM && _makanan.TryGetValue(nmM, out var hM)) ? hM : 0m;
            var subMakanan = hargaMakanan * (decimal)numMakanan.Value;
            txtSubMakanan.Text = subMakanan.ToString("C0", _id);

            // Subtotal minuman
            var hargaMinuman = (cmbMinuman.SelectedItem is string nmN && _minuman.TryGetValue(nmN, out var hN)) ? hN : 0m;
            var subMinuman = hargaMinuman * (decimal)numMinuman.Value;
            txtSubMinuman.Text = subMinuman.ToString("C0", _id);

            // Total
            var total = subMakanan + subMinuman;
            txtTotal.Text = total.ToString("C0", _id);

            // Recalc kembalian jika bayar sudah diisi
            HitungKembalian();
        }

        private void HitungKembalian()
        {
            var total = AmbilHarga(txtTotal);

            if (decimal.TryParse(txtBayar.Text.Replace(".", "").Replace(",", ""), out var bayarSimple))
            {
                // kalau user ketik tanpa format Rp
                var kembali = bayarSimple - total;
                txtKembali.Text = (kembali < 0 ? 0 : kembali).ToString("C0", _id);
            }
            else if (decimal.TryParse(txtBayar.Text, NumberStyles.Currency, _id, out var bayarRp))
            {
                var kembali = bayarRp - total;
                txtKembali.Text = (kembali < 0 ? 0 : kembali).ToString("C0", _id);
            }
            else
            {
                txtKembali.Text = "Rp0";
            }
        }

        private void ProsesStruk()
        {
            var total = AmbilHarga(txtTotal);

            // validasi sederhana
            if (string.IsNullOrWhiteSpace(txtKasir.Text))
            {
                MessageBox.Show("Nama kasir harus diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKasir.Focus();
                return;
            }

            if (!decimal.TryParse(txtBayar.Text, NumberStyles.Currency, _id, out var bayar) &&
                !decimal.TryParse(txtBayar.Text.Replace(".", "").Replace(",", ""), out bayar))
            {
                MessageBox.Show("Isi nominal Bayar dengan benar.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBayar.Focus();
                return;
            }

            if (bayar < total)
            {
                MessageBox.Show("Uang bayar kurang dari total.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string makanan = cmbMakanan.SelectedItem?.ToString() ?? "-";
            string minuman = cmbMinuman.SelectedItem?.ToString() ?? "-";

            string struk =
                $"STRUK PENJUALAN\n" +
                $"Tanggal : {DateTime.Now:dd/MM/yyyy HH:mm}\n" +
                $"Kasir   : {txtKasir.Text}\n\n" +

                $"Makanan : {makanan}\n" +
                $"Qty     : {numMakanan.Value}\n" +
                $"Harga   : {AmbilHarga(txtHargaMakanan).ToString("C0", _id)}\n" +
                $"SubTot  : {AmbilHarga(txtSubMakanan).ToString("C0", _id)}\n\n" +

                $"Minuman : {minuman}\n" +
                $"Qty     : {numMinuman.Value}\n" +
                $"Harga   : {AmbilHarga(txtHargaMinuman).ToString("C0", _id)}\n" +
                $"SubTot  : {AmbilHarga(txtSubMinuman).ToString("C0", _id)}\n\n" +

                $"TOTAL   : {total.ToString("C0", _id)}\n" +
                $"BAYAR   : {bayar.ToString("C0", _id)}\n" +
                $"KEMBALI : {(bayar - total).ToString("C0", _id)}";

            MessageBox.Show(struk, "Struk Penjualan", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ResetForm()
        {
            cmbMakanan.SelectedIndex = -1;
            cmbMinuman.SelectedIndex = -1;

            numMakanan.Value = 0;
            numMinuman.Value = 0;

            txtHargaMakanan.Text = "";
            txtHargaMinuman.Text = "";
            txtSubMakanan.Text = "Rp0";
            txtSubMinuman.Text = "Rp0";

            txtTotal.Text = "Rp0";
            txtBayar.Clear();
            txtKembali.Text = "Rp0";

            // nama kasir manual sesuai requirement
            // txtKasir.Clear(); // kalau mau kosongkan juga, uncomment
        }
    }
}
