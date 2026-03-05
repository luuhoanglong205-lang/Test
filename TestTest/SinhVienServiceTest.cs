using NUnit.Framework;
using Test;

namespace TestTest;

[TestFixture]
public class SinhVienServiceTest
{
    SinhVienService service;

    [SetUp]
    public void Setup()
    {
        service = new SinhVienService();
    }

    [Test]
    public void SuaSinhVien_HopLe()
    {
        SinhVien sv = new SinhVien()
        {
            maSV = "SV01",
            ten = "An",
            tuoi = 21,
            diemTrungBinh = 8,
            kyHoc = 6,
            chuyenNganh = "CNTT"
        };

        var result = service.SuaSinhVien("SV01", sv);

        Assert.That(result, Is.EqualTo("Sửa thành công"));
    }

    [Test]
    public void SuaSinhVien_KhongTonTai()
    {
        SinhVien sv = new SinhVien()
        {
            maSV = "SV02",
            ten = "An",
            tuoi = 21,
            diemTrungBinh = 8,
            kyHoc = 6,
            chuyenNganh = "CNTT"
        };

        var result = service.SuaSinhVien("SV99", sv);

        Assert.That(result, Is.EqualTo("Không tìm thấy sinh viên"));
    }

    [Test]
    public void SuaSinhVien_MaSVRong()
    {
        SinhVien sv = new SinhVien()
        {
            maSV = "",
            ten = "An",
            tuoi = 21,
            diemTrungBinh = 8,
            kyHoc = 6,
            chuyenNganh = "CNTT"
        };

        var result = service.SuaSinhVien("SV01", sv);

        Assert.That(result, Is.EqualTo("Không được để trống"));
    }

    [Test]
    public void SuaSinhVien_TenRong()
    {
        SinhVien sv = new SinhVien()
        {
            maSV = "SV01",
            ten = "",
            tuoi = 21,
            diemTrungBinh = 8,
            kyHoc = 6,
            chuyenNganh = "CNTT"
        };

        var result = service.SuaSinhVien("SV01", sv);

        Assert.That(result, Is.EqualTo("Không được để trống"));
    }

    [Test]
    public void SuaSinhVien_ChuyenNganhRong()
    {
        SinhVien sv = new SinhVien()
        {
            maSV = "SV01",
            ten = "An",
            tuoi = 21,
            diemTrungBinh = 8,
            kyHoc = 6,
            chuyenNganh = ""
        };

        var result = service.SuaSinhVien("SV01", sv);

        Assert.That(result, Is.EqualTo("Không được để trống"));
    }
}