//-----------------------------------------------------------------------
// <copyright file="SatisFaturaDetay.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

using System.ComponentModel;

namespace BXCariHesap.Module.BusinessObjects;

[DefaultListViewOptions(true, NewItemRowPosition.Top)]
public class SatisFaturaDetay(Session fSession) : BaseObject(fSession)
{
    StokHareket fStokHareketi;
    decimal fTutar;
    decimal fIndirimTutar;
    decimal fIndirimOran;
    decimal fIndirimsizTutar;
    decimal fBirimFiyat;
    decimal fMiktar;
    Stok fStok;
    SatisFatura fFatura;

    [Association("SatisFatura-SatisFaturaDetays")]
    public SatisFatura Fatura
    {
        get => fFatura;
        set => SetPropertyValue(nameof(Fatura), ref fFatura, value);
    }


    public Stok Stok
    {
        get => fStok;
        set => SetPropertyValue(nameof(Stok), ref fStok, value);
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
    public decimal IndirimTutar
    {
        get => fIndirimTutar;
        set => SetPropertyValue(nameof(IndirimTutar), ref fIndirimTutar, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal Tutar
    {
        get => fTutar;
        set => SetPropertyValue(nameof(Tutar), ref fTutar, value);
    }

    [Browsable(false)]
    public StokHareket StokHareketi
    {
        get => fStokHareketi;
        set => SetPropertyValue(nameof(StokHareketi), ref fStokHareketi, value);
    }
}
