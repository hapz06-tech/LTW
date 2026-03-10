using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTap
{
    public partial class Form1 : Form
    {
        int STT = 1;
        public Form1()
        {
            InitializeComponent();
        }
        
        private void chonMay(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if(btn.BackColor != Color.Red)
            {
                btn.BackColor = Color.Red;
            }
            else
            {
                MessageBox.Show("Máy đã được sử dụng. Vui lòng chọn máy khác");
            }

        }

        private void textBox_Leave(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            try
            {
                int number = Convert.ToInt32(tb.Text);
                if(number > 24)
                {
                    MessageBox.Show("Nhập lại số giờ không quá 24");
                }    
            }
            catch (FormatException)
            {
                MessageBox.Show("Lỗi: Số vừa nhập không phải số nguyên");
            }
            catch (OverflowException)
            {
                MessageBox.Show("Lỗi: Số vừa nhập vượt quá giới hạn cho phép");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi " + ex.Message); 
            } 
            
        }

        private void btThanhToan1_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int currentRow = tlpQuanLyMay.GetPositionFromControl(btn).Row;
            try
            {
                Panel pnlGioVao = (Panel)tlpQuanLyMay.GetControlFromPosition(1, currentRow);
                Panel pnlGioRa = (Panel)tlpQuanLyMay.GetControlFromPosition(2, currentRow);
                Panel pnlThanhToan = (Panel)tlpQuanLyMay.GetControlFromPosition(3, currentRow);
                

                TextBox txtVao = pnlGioVao.Controls.OfType<TextBox>().FirstOrDefault();
                TextBox txtRa = pnlGioRa.Controls.OfType<TextBox>().FirstOrDefault();
                TextBox txtTien = pnlThanhToan.Controls.OfType<TextBox>().FirstOrDefault();

                Button btnMay = (Button)tlpQuanLyMay.GetControlFromPosition(0, currentRow);

                

                if(txtVao != null && txtRa != null && txtTien != null)
                {
                    if (int.TryParse(txtVao.Text, out int gioVao) && int.TryParse(txtRa.Text, out int gioRa))
                    {
                        int soGioChoi = gioRa - gioVao;

                        if (soGioChoi <= 0)
                        {
                            soGioChoi += 24;
                        }

                        int donGia = 5000;
                        int tongTien = soGioChoi * donGia;

                        txtTien.Text = tongTien.ToString();
                        btnMay.BackColor = Color.DarkGray;
                        dgvThongKe.Rows.Add(STT, currentRow + 1, gioVao, gioRa, soGioChoi, donGia + "/1 giờ", tongTien);
                        STT++;
                        txtVao.Text = "";
                        txtRa.Text = "";
                        txtTien.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi " + ex.Message);
            }
        }
    }
}
