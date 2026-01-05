//-----------------------------------------------------------------------
// <copyright file="CariHesap.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;

using System.ComponentModel;

namespace BXCariHesap.Module.BusinessObjects;

[DefaultClassOptions]
[XafDisplayName("Cari Hesap Kartı")]
[DefaultProperty(nameof(Unvani))]
public class CariHesap(Session session) : XPObject(session)
{
    string fTelefon;
    string fAdres;
    string fUnvani;
    string fKodu;

    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    public string Kodu
    {
        get => fKodu;
        set => SetPropertyValue(nameof(Kodu), ref fKodu, value);
    }


    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    public string Unvani
    {
        get => fUnvani;
        set => SetPropertyValue(nameof(Unvani), ref fUnvani, value);
    }


    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    public string Adres
    {
        get => fAdres;
        set => SetPropertyValue(nameof(Adres), ref fAdres, value);
    }


    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    public string Telefon
    {
        get => fTelefon;
        set => SetPropertyValue(nameof(Telefon), ref fTelefon, value);
    }

    [PersistentAlias("IsNull(HesapHarekets.Sum(Borc - Alacak),0m)")]
    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal Stokta => (decimal)EvaluateAlias(nameof(Stokta));


    [Association("CariHesap-HesapHarekets")]
    public XPCollection<HesapHareket> HesapHarekets => GetCollection<HesapHareket>(nameof(HesapHarekets));
}
