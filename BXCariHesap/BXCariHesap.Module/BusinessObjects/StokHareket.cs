//-----------------------------------------------------------------------
// <copyright file="StokHareket.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using BXCariHesap.Module.Base;

using DevExpress.ExpressApp.Model;
using DevExpress.Xpo;

namespace BXCariHesap.Module.BusinessObjects;

public class StokHareket(Session fSession) : OperationBaseObject(fSession)
{
    decimal fCikan;
    decimal fGiren;
    string fAciklama;
    Stok fStok;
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


    [Association("Stok-StokHarekets")]
    public Stok Stok
    {
        get => fStok;
        set => SetPropertyValue(nameof(Stok), ref fStok, value);
    }


    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    public string Aciklama
    {
        get => fAciklama;
        set => SetPropertyValue(nameof(Aciklama), ref fAciklama, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal Giren
    {
        get => fGiren;
        set => SetPropertyValue(nameof(Giren), ref fGiren, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal Cikan
    {
        get => fCikan;
        set => SetPropertyValue(nameof(Cikan), ref fCikan, value);
    }

    [PersistentAlias(
        "IsNull([<StokHareket>][Stok = ^.Stok And (Tarih < ^.Tarih OR (Tarih == ^.Tarih AND Oid < ^.Oid))].Sum(Giren - Cikan),0m) + (Giren - Cikan)")]
    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal Kalan => (decimal)EvaluateAlias(nameof(Kalan));
}