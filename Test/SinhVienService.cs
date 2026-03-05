using System.Collections.Generic;
using System.Linq;

namespace Test
{
    public class SinhVienService
    {
        public List<SinhVien> listSV = new List<SinhVien>()
        {
            new SinhVien
            {
                maSV="SV01",
                ten="Long",
                tuoi=20,
                diemTrungBinh=7,
                kyHoc=5,
                chuyenNganh="CNTT"
            }
        };

        public string SuaSinhVien(string maSV, SinhVien svMoi)
        {
            if (string.IsNullOrEmpty(svMoi.maSV) ||
                string.IsNullOrEmpty(svMoi.ten) ||
                string.IsNullOrEmpty(svMoi.chuyenNganh))
            {
                return "Không được để trống";
            }

            var sv = listSV.FirstOrDefault(x => x.maSV == maSV);

            if (sv == null)
            {
                return "Không tìm thấy sinh viên";
            }

            sv.maSV = svMoi.maSV;
            sv.ten = svMoi.ten;
            sv.tuoi = svMoi.tuoi;
            sv.diemTrungBinh = svMoi.diemTrungBinh;
            sv.kyHoc = svMoi.kyHoc;
            sv.chuyenNganh = svMoi.chuyenNganh;

            return "Sửa thành công";
        }
    }
}