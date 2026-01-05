//-----------------------------------------------------------------------
// <copyright file="HesapHareket.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using BXCariHesap.Module.Base;

using DevExpress.ExpressApp.Model;
using DevExpress.Xpo;

namespace BXCariHesap.Module.BusinessObjects;

public class HesapHareket(Session fSession) : OperationBaseObject(fSession)
{
    decimal fAlacak;
    decimal fBorc;
    string fAciklama;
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


    [Association("CariHesap-HesapHarekets")]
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

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal Borc
    {
        get => fBorc;
        set => SetPropertyValue(nameof(Borc), ref fBorc, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal Alacak
    {
        get => fAlacak;
        set => SetPropertyValue(nameof(Alacak), ref fAlacak, value);
    }

    [PersistentAlias(
        "IsNull([<HesapHareket>][Hesap = ^.Hesap And (Tarih < ^.Tarih OR (Tarih == ^.Tarih AND Oid < ^.Oid))].Sum(Borc - Alacak),0m) + (Borc - Alacak)")]
    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal Bakiye => (decimal)EvaluateAlias(nameof(Bakiye));
}