namespace TestTest;
using Test;

[TestFixture]
public class TinhTongTest
{
    TinhTong tinhTong;

    [SetUp]
    public void Setup()
    {
        tinhTong = new TinhTong();
    }

    [Test]
    public void TingTong_MangHopLe()
    {
        int[] arr = { 1, 2, 3, 4, 5 };
        int result = tinhTong.TinhTongCacSo(arr);
        Assert.That(result, Is.EqualTo(15));
    }

    [Test]
    public void TingTong_MangChuaSoAm()
    {
        int[] arr = { -1, -2, -3, -4, -5 };
        int result = tinhTong.TinhTongCacSo(arr);
        Assert.That(result, Is.EqualTo(-15));
    }

    [Test]
    public void TingTong_Mang1PhanTu()
    {
        int[] arr = { 5 };
        int result = tinhTong.TinhTongCacSo(arr);
        Assert.That(result, Is.EqualTo(5));
    }

    [Test]
    public void TingTong_MangRong()
    {
        int[] arr = { };
        int result = tinhTong.TinhTongCacSo(arr);
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void TingTong_MangNull()
    {
        int[] arr = null;
        int result = tinhTong.TinhTongCacSo(arr);
        Assert.That(result, Is.EqualTo(0));
    }
}