//-----------------------------------------------------------------------
// <copyright file="TeslimSekli.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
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
[XafDisplayName("Teslim Şekli")]
[DefaultProperty(nameof(Tanim))]
public class TeslimSekli(Session fSession) : XPObject(fSession)
{
    string fTanim;

    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    public string Tanim
    {
        get => fTanim;
        set => SetPropertyValue(nameof(Tanim), ref fTanim, value);
    }
}