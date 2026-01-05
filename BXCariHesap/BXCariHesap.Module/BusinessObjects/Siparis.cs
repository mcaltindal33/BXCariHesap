//-----------------------------------------------------------------------
// <copyright file="Siparis.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace BXCariHesap.Module.BusinessObjects;

[DefaultClassOptions]
[XafDisplayName("Sipariş Formu")]
[DefaultProperty(nameof(Kodu))]
public class Siparis(Session fSession) : BaseObject(fSession)
{
    TeslimSekli fTeslimSekli;
    string fAciklama;
    decimal fGenelToplam;
    decimal fIndirimToplam;
    decimal fAltToplam;
    Teklif fTeklif;
    CariHesap fHesap;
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


    public CariHesap Hesap
    {
        get => fHesap;
        set => SetPropertyValue(nameof(Hesap), ref fHesap, value);
    }


    public TeslimSekli TeslimSekli
    {
        get => fTeslimSekli;
        set => SetPropertyValue(nameof(TeslimSekli), ref fTeslimSekli, value);
    }

    [VisibleInDetailView(false)]
    public Teklif Teklif
    {
        get => fTeklif;
        set => SetPropertyValue(nameof(Teklif), ref fTeklif, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal AltToplam
    {
        get => fAltToplam;
        set => SetPropertyValue(nameof(AltToplam), ref fAltToplam, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal IndirimToplam
    {
        get => fIndirimToplam;
        set => SetPropertyValue(nameof(IndirimToplam), ref fIndirimToplam, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal GenelToplam
    {
        get => fGenelToplam;
        set => SetPropertyValue(nameof(GenelToplam), ref fGenelToplam, value);
    }


    [Size(SizeAttribute.Unlimited)]
    public string Aciklama
    {
        get => fAciklama;
        set => SetPropertyValue(nameof(Aciklama), ref fAciklama, value);
    }


    [Association("Siparis-SiparisDetays")]
    public XPCollection<SiparisDetay> SiparisDetays => GetCollection<SiparisDetay>(nameof(SiparisDetays));
}
