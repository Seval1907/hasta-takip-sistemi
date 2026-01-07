using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections.Generic;

namespace hastaTakipSistemi
{
    public partial class frmAnaSayfa : Form
    {
        DataTable aiEgitimVerisi;
        public frmAnaSayfa()
        {
            InitializeComponent();
        }
        frmSqlBaglanti bgl = new frmSqlBaglanti();

        private void frmAnaSayfa_Load(object sender, EventArgs e)
        {

            Listele();
            durumDoldur();
            bolumDoldur();
            aiEgitimVerisi = new DataTable();
            AiEgitimVerisiniDoldur();
        }
        private void Listele()
        {
            SqlCommand liste = new SqlCommand("listele", bgl.baglan());
            SqlDataAdapter da = new SqlDataAdapter(liste);
            DataTable dt = new DataTable();
            da.Fill(dt);
            gridControl1.DataSource = dt;
        }
        private void durumDoldur()
        {
            SqlCommand cmd = new SqlCommand("durumDoldur", bgl.baglan());
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            txtDurum.Properties.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                txtDurum.Properties.Items.Add(row["durumAd"].ToString());
            }

            txtDurum.Properties.NullText = "Durum Seçiniz";
        }
        private void bolumDoldur()
        {
            SqlCommand bolum = new SqlCommand("bolumDoldur", bgl.baglan());
            bolum.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(bolum);
            DataTable dt = new DataTable();
            da.Fill(dt);

            txtBolum.Properties.Items.Clear();

            foreach (DataRow row in dt.Rows)
            {
                txtBolum.Properties.Items.Add(row["bolumAd"].ToString());
            }

            txtBolum.Properties.NullText = "Bölüm Seçiniz";
        }

        private void tableLayoutPanel1_Paint_2(object sender, PaintEventArgs e)
        {
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {
        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0) return;

            txtID.Text = gridView1.GetFocusedRowCellValue("ID")?.ToString();
            txtAd.Text = gridView1.GetFocusedRowCellValue("hAd")?.ToString();
            txtSoyad.Text = gridView1.GetFocusedRowCellValue("hSoyad")?.ToString();
            txtTc.Text = gridView1.GetFocusedRowCellValue("hTc")?.ToString();
            txtTelefon.Text = gridView1.GetFocusedRowCellValue("hTel")?.ToString();
            txtYas.Text = gridView1.GetFocusedRowCellValue("hYas")?.ToString();
            txtCinsiyet.Text = gridView1.GetFocusedRowCellValue("hCinsiyet")?.ToString();
            txtSikayet.Text = gridView1.GetFocusedRowCellValue("hSikayet")?.ToString();
            txtTarih.Text = gridView1.GetFocusedRowCellValue("kTarih")?.ToString();
            txtDurum.Text = gridView1.GetFocusedRowCellValue("hDurum")?.ToString();
            txtBolum.Text = gridView1.GetFocusedRowCellValue("hBolum")?.ToString();
            labelControl2.Text = gridView1.GetFocusedRowCellValue("hExMi")?.ToString();


        }

        private void rbEvet_CheckedChanged(object sender, EventArgs e)
        {

            if (rbEvet.Checked)
            {
                labelControl2.Text = "True";
            }
            else
            {
                labelControl2.Text = "False";
            }
        }

        private void labelControl2_TextChanged(object sender, EventArgs e)
        {
            if (labelControl2.Text == "True")
            {
                rbEvet.Checked = true;
            }
            else
            {
                rbHayir.Checked = true;
            }

        }

        private void gridControl1_Click_1(object sender, EventArgs e)
        {

        }

        private void gridView1_FocusedRowChanged_1(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0) return;

            txtID.Text = gridView1.GetFocusedRowCellValue("ID")?.ToString();
            txtAd.Text = gridView1.GetFocusedRowCellValue("hAd")?.ToString();
            txtSoyad.Text = gridView1.GetFocusedRowCellValue("hSoyad")?.ToString();
            txtTc.Text = gridView1.GetFocusedRowCellValue("hTc")?.ToString();
            txtTelefon.Text = gridView1.GetFocusedRowCellValue("hTel")?.ToString();
            txtYas.Text = gridView1.GetFocusedRowCellValue("hYas")?.ToString();
            txtCinsiyet.Text = gridView1.GetFocusedRowCellValue("hCinsiyet")?.ToString();
            txtSikayet.Text = gridView1.GetFocusedRowCellValue("hSikayet")?.ToString();
            txtTarih.Text = gridView1.GetFocusedRowCellValue("kTarih")?.ToString();
            txtDurum.Text = gridView1.GetFocusedRowCellValue("hDurum")?.ToString();
            txtBolum.Text = gridView1.GetFocusedRowCellValue("hBolum")?.ToString();
            labelControl2.Text = gridView1.GetFocusedRowCellValue("hExMi")?.ToString();

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtAd.Text != "" && txtSoyad.Text != "" && txtTc.Text != "" && txtTelefon.Text != "" && txtYas.Text != "" && txtCinsiyet.Text != "" && txtSikayet.Text != "" && txtDurum.Text != "" && txtBolum.Text != "")
            {
                kaydet();
            }
            else
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void kaydet()
        {
            SqlCommand kaydet = new SqlCommand("kaydet", bgl.baglan());
            kaydet.CommandType = CommandType.StoredProcedure;

            kaydet.Parameters.AddWithValue("ad", txtAd.Text);
            kaydet.Parameters.AddWithValue("soyad", txtSoyad.Text);
            kaydet.Parameters.AddWithValue("tc", txtTc.Text);
            kaydet.Parameters.AddWithValue("tel", txtTelefon.Text);
            kaydet.Parameters.AddWithValue("yas", int.Parse(txtYas.Text));
            kaydet.Parameters.AddWithValue("cins", txtCinsiyet.Text);
            kaydet.Parameters.AddWithValue("sikayet", txtSikayet.Text);
            kaydet.Parameters.AddWithValue("tarih", DateTime.Now);
            kaydet.Parameters.AddWithValue("durum", txtDurum.EditValue);
            kaydet.Parameters.AddWithValue("bolum", txtBolum.EditValue);
            kaydet.Parameters.AddWithValue("ex", lblEx.Text == "True" ? 1 : 0);
            int bolumId = BolumIdGetir(txtBolum.Text);


            kaydet.ExecuteNonQuery();

            MessageBox.Show("Kayıt Başarıyla Eklendi", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            sil();
        }
        private void sil()
        {
            if (MessageBox.Show(txtID.Text + " numaralı kayıt silinecek. Onaylıyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SqlCommand sil = new SqlCommand("sil", bgl.baglan());
                sil.CommandType = CommandType.StoredProcedure;
                sil.Parameters.AddWithValue("id", int.Parse(txtID.Text));
                sil.ExecuteNonQuery();
                MessageBox.Show("Kayıt Başarıyla Silindi", "Kayıt Silme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(
        txtID.Text + " numaralı kayıt güncellenecek. Onaylıyor musunuz?",
        "Onay",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (dr == DialogResult.Yes)
            {
                guncelle();
            }
        }
        private void guncelle()
        {
            SqlCommand guncelle = new SqlCommand("guncelle", bgl.baglan());
            guncelle.CommandType = CommandType.StoredProcedure;

            guncelle.Parameters.AddWithValue("id", int.Parse(txtID.Text));
            guncelle.Parameters.AddWithValue("ad", txtAd.Text);
            guncelle.Parameters.AddWithValue("soyad", txtSoyad.Text);
            guncelle.Parameters.AddWithValue("tc", txtTc.Text);
            guncelle.Parameters.AddWithValue("tel", txtTelefon.Text);
            guncelle.Parameters.AddWithValue("yas", int.Parse(txtYas.Text));
            guncelle.Parameters.AddWithValue("cins", txtCinsiyet.Text);
            guncelle.Parameters.AddWithValue("sikayet", txtSikayet.Text);
            guncelle.Parameters.AddWithValue("tarih", DateTime.Now);
            guncelle.Parameters.AddWithValue("durum", txtDurum.EditValue);
            guncelle.Parameters.AddWithValue("bolum", txtBolum.EditValue);

            if (lblEx.Text == "True")
                guncelle.Parameters.AddWithValue("ex", 1);
            else
                guncelle.Parameters.AddWithValue("ex", 0);

            guncelle.ExecuteNonQuery();


            guncelle.ExecuteNonQuery();
            Listele();

            MessageBox.Show("Güncelleme İşlemi Başarılı", "Güncelleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information
            );
        }

        private void btnFormuTemizle_Click(object sender, EventArgs e)
        {
            temizle();
        }
        private void temizle()
        {
            txtAd.Text = "";
            txtBolum.Text = "";
            txtCinsiyet.Text = "";
            txtDurum.Text = "";
            txtID.Text = "";
            txtSikayet.Text = "";
            txtSoyad.Text = "";
            txtTarih.Text = "";
            txtTc.Text = "";
            txtTelefon.Text = "";
            txtYas.Text = "";
            rbHayir.Checked = true;
            labelControl2.Text = "False";
        }

        private void btnIstetistic_Click(object sender, EventArgs e)
        {
            frmIstatistic fr = new frmIstatistic();
            fr.Show();
        }
        void AiEgitimVerisiniDoldur()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "sp_AiEgitimVerisi",
                bgl.baglan()
            );

            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.Fill(aiEgitimVerisi);
        }
        string AiBolumOner(string sikayet)
        {
            if (aiEgitimVerisi == null || aiEgitimVerisi.Rows.Count == 0) return "";
            if (string.IsNullOrWhiteSpace(sikayet)) return "";

            string[] yeni = sikayet.ToLower().Split(' ');


            int bestScore = -1;
            string bestBolum = "";

            foreach (DataRow r in aiEgitimVerisi.Rows)
            {
                string eskiSikayet = r["hSikayet"].ToString().ToLower();
                string eskiBolum = r["hBolum"].ToString();

                int score = 0;
                foreach (var w in yeni)
                    if (w.Length >= 3 && eskiSikayet.Contains(w)) score++;

                if (score > bestScore)
                {
                    bestScore = score;
                    bestBolum = eskiBolum;
                }
            }

            return bestBolum; 
        }

        private void btnAiOner_Click(object sender, EventArgs e)
        {
            string bolumId = AiBolumOner(txtSikayet.Text);      
            string bolumAd = BolumAdiGetir(bolumId);            

            txtBolum.Text = bolumAd;                            
            MessageBox.Show("AI önerisi: " + bolumAd + " (benzer şikayetlere göre)");

        }
        string BolumAdiGetir(string bolumId)
        {
            using (SqlCommand cmd = new SqlCommand("sp_BolumAdiGetir", bgl.baglan()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BolumID", int.Parse(bolumId));

                object sonuc = cmd.ExecuteScalar();
                return sonuc == null ? bolumId : sonuc.ToString();
            }
        }
        int BolumIdGetir(string bolumAd)
        {
            using (SqlCommand cmd = new SqlCommand("select bolumID from tbl_Bolum where bolumAd=@ad", bgl.baglan()))
            {
                cmd.Parameters.AddWithValue("@ad", bolumAd);
                object sonuc = cmd.ExecuteScalar();
                return sonuc == null ? 0 : Convert.ToInt32(sonuc);
            }
        }


    }
}
    
    


