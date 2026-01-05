//-----------------------------------------------------------------------
// <copyright file="Kasa.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;

using System.ComponentModel;

namespace BXCariHesap.Module.BusinessObjects;

[DefaultClassOptions]
[XafDisplayName("Kasa Kartı")]
[DefaultProperty(nameof(Tanim))]
public class Kasa(Session session) : XPObject(session)
{
    string fTanim;
    string fKodu;

    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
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

    [Association("Kasa-KasaHarekets")]
    public XPCollection<KasaHareket> KasaHarekets => GetCollection<KasaHareket>(nameof(KasaHarekets));
}
