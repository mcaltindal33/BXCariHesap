//-----------------------------------------------------------------------
// <copyright file="SiparisDetay.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace BXCariHesap.Module.BusinessObjects;

[DefaultListViewOptions(true, NewItemRowPosition.Top)]
public class SiparisDetay(Session fSession) : BaseObject(fSession)
{
    decimal fTutar;
    decimal fIndirimtutar;
    decimal fIndirimOran;
    decimal fIndirimsizTutar;
    decimal fBirimFiyat;
    decimal fMiktar;
    Stok fUrun;
    Siparis fSiparis;

    [Association("Siparis-SiparisDetays")]
    public Siparis Siparis
    {
        get => fSiparis;
        set => SetPropertyValue(nameof(Siparis), ref fSiparis, value);
    }


    public Stok Urun
    {
        get => fUrun;
        set => SetPropertyValue(nameof(Urun), ref fUrun, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal Miktar
    {
        get => fMiktar;
        set => SetPropertyValue(nameof(Miktar), ref fMiktar, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal BirimFiyat
    {
        get => fBirimFiyat;
        set => SetPropertyValue(nameof(BirimFiyat), ref fBirimFiyat, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal IndirimsizTutar
    {
        get => fIndirimsizTutar;
        set => SetPropertyValue(nameof(IndirimsizTutar), ref fIndirimsizTutar, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal IndirimOran
    {
        get => fIndirimOran;
        set => SetPropertyValue(nameof(IndirimOran), ref fIndirimOran, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal Indirimtutar
    {
        get => fIndirimtutar;
        set => SetPropertyValue(nameof(Indirimtutar), ref fIndirimtutar, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal Tutar
    {
        get => fTutar;
        set => SetPropertyValue(nameof(Tutar), ref fTutar, value);
    }
}