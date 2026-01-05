//-----------------------------------------------------------------------
// <copyright file="AlisFatura.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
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
[XafDisplayName("Alış Fatura")]
[DefaultProperty(nameof(Kodu))]
public class AlisFatura(Session fSession) : BaseObject(fSession)
{
    public override void AfterConstruction()
    {
        base.AfterConstruction();
        Tarih = DateTime.Now;
    }


    HesapHareket fCariHareketi;
    decimal fGenelToplam;
    decimal fIndirimToplam;
    decimal fAltToplam;
    string fAciklama;
    CariHesap fHesap;
    DateTime fTarih;
    string fKodu;

    // ALS-FT-25-12-30-00004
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


    public CariHesap Hesap
    {
        get => fHesap;
        set => SetPropertyValue(nameof(Hesap), ref fHesap, value);
    }


    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    public string Aciklama
    {
        get => fAciklama;
        set => SetPropertyValue(nameof(Aciklama), ref fAciklama, value);
    }


    public decimal AltToplam
    {
        get => fAltToplam;
        set => SetPropertyValue(nameof(AltToplam), ref fAltToplam, value);
    }


    public decimal IndirimToplam
    {
        get => fIndirimToplam;
        set => SetPropertyValue(nameof(IndirimToplam), ref fIndirimToplam, value);
    }


    public decimal GenelToplam
    {
        get => fGenelToplam;
        set => SetPropertyValue(nameof(GenelToplam), ref fGenelToplam, value);
    }

    [Browsable(false)]
    public HesapHareket CariHareketi
    {
        get => fCariHareketi;
        set => SetPropertyValue(nameof(CariHareketi), ref fCariHareketi, value);
    }

    [Association("AlisFatura-AlisFaturaDetays")]
    public XPCollection<AlisFaturaDetay> AlisFaturaDetays => GetCollection<AlisFaturaDetay>(nameof(AlisFaturaDetays));
}