//-----------------------------------------------------------------------
// <copyright file="KasaTahsilat.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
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
[XafDisplayName("Kasa Tahsilat Fişi")]
[DefaultProperty(nameof(Kodu))]
public class KasaTahsilat(Session fSession) : BaseObject(fSession)
{
    HesapHareket fCariHareketi;
    KasaHareket fKasaHareketi;
    string fAciklama;
    decimal fTutar;
    CariHesap fHesap;
    Kasa fKasa;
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


    public Kasa Kasa
    {
        get => fKasa;
        set => SetPropertyValue(nameof(Kasa), ref fKasa, value);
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
    public KasaHareket KasaHareketi
    {
        get => fKasaHareketi;
        set => SetPropertyValue(nameof(KasaHareketi), ref fKasaHareketi, value);
    }

    [Browsable(false)]
    public HesapHareket CariHareketi
    {
        get => fCariHareketi;
        set => SetPropertyValue(nameof(CariHareketi), ref fCariHareketi, value);
    }
}
