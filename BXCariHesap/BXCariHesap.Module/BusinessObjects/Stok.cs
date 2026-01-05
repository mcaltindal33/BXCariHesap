//-----------------------------------------------------------------------
// <copyright file="Stok.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

using System.ComponentModel;

namespace BXCariHesap.Module.BusinessObjects;

[DefaultClassOptions]
[XafDisplayName("Stok Kartı")]
[DefaultProperty(nameof(Tanim))]
public class Stok(Session fSession) : XPObject(fSession)
{
    decimal fBirimFiyat;
    string fTanim;
    string fKodu;

    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    [VisibleInLookupListView(true)]
    public string Kodu
    {
        get => fKodu;
        set => SetPropertyValue(nameof(Kodu), ref fKodu, value);
    }


    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    public string Tanim
    {
        get => fTanim;
        set => SetPropertyValue(nameof(Tanim), ref fTanim, value);
    }

    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    [VisibleInLookupListView(true)]
    public decimal BirimFiyat
    {
        get => fBirimFiyat;
        set => SetPropertyValue(nameof(BirimFiyat), ref fBirimFiyat, value);
    }

    [PersistentAlias(
    "IsNull([<StokHareket>].Sum(Giren - Cikan),0m)")]
    [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
    [ModelDefault(Genels.EditMask, Genels.FormatN2)]
    public decimal Stokta => (decimal)EvaluateAlias(nameof(Stokta));


    [Association("Stok-StokHarekets")]
    public XPCollection<StokHareket> StokHarekets => GetCollection<StokHareket>(nameof(StokHarekets));
}
