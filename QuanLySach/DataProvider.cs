using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySach
{
    internal class DataProvider
    {
        private string strKetNoi = "Data Source=DESKTOP-8F8PNHD;Initial Catalog=QuanLySach;Integrated Security=True";

        // 1. Hàm lấy dữ liệu (Dùng cho SELECT để đổ vào DataGridView)
        public DataTable ExecuteQuery(string query)
        {
            DataTable data = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(strKetNoi))
                {
                    conn.Open();
                    SqlCommand command = new SqlCommand(query, conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(data);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truy vấn: " + ex.Message);
            }
            return data;
        }

        // 2. Hàm thực thi lệnh (Dùng cho INSERT, UPDATE, DELETE)
        // Trả về số dòng bị ảnh hưởng ( > 0 là thành công)
        public int ExecuteNonQuery(string query)
        {
            int data = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(strKetNoi))
                {
                    conn.Open();
                    SqlCommand command = new SqlCommand(query, conn);
                    data = command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi: " + ex.Message);
            }
            return data;
        }
    }
}
