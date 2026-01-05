//-----------------------------------------------------------------------
// <copyright file="BankaTahsilat.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

using System.ComponentModel;

namespace BXCariHesap.Module.BusinessObjects;

[DefaultClassOptions]
[XafDisplayName("Banka Tahsilat Fişi")]
[DefaultProperty(nameof(Kodu))]
public class BankaTahsilat(Session fSession) : BaseObject(fSession)
{
    HesapHareket fHesapHareketi;
    BankaHareket fBankaHareketi;
    string fAciklama;
    decimal fTutar;
    CariHesap fHesap;
    Banka fBanka;
    DateTime fTarih;
    string fKodu;

    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    public string Kodu
    {
        get => fKodu;
        set => SetPropertyValue(nameof(Kodu), ref fKodu, value);
    }


    public DateTime Tarih
    {
        get => fTarih;
        set => SetPropertyValue(nameof(Tarih), ref fTarih, value);
    }


    public Banka Banka
    {
        get => fBanka;
        set => SetPropertyValue(nameof(Banka), ref fBanka, value);
    }


    public CariHesap Hesap
    {
        get => fHesap;
        set => SetPropertyValue(nameof(Hesap), ref fHesap, value);
    }


    public decimal Tutar
    {
        get => fTutar;
        set => SetPropertyValue(nameof(Tutar), ref fTutar, value);
    }


    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    public string Aciklama
    {
        get => fAciklama;
        set => SetPropertyValue(nameof(Aciklama), ref fAciklama, value);
    }

    [Browsable(false)]
    public BankaHareket BankaHareketi
    {
        get => fBankaHareketi;
        set => SetPropertyValue(nameof(BankaHareketi), ref fBankaHareketi, value);
    }

    [Browsable(false)]
    public HesapHareket HesapHareketi
    {
        get => fHesapHareketi;
        set => SetPropertyValue(nameof(HesapHareketi), ref fHesapHareketi, value);
    }
}
