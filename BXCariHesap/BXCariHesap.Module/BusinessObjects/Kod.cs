//-----------------------------------------------------------------------
// <copyright file="Kod.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Utils;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;

using System.ComponentModel;

namespace BXCariHesap.Module.BusinessObjects;

[DefaultClassOptions]
[XafDisplayName("Evrak Kod Tanım")]
public class Kod(Session fSession) : XPObject(fSession)
{
    int fDeger;
    int fNumarataj;
    string fAyrac;
    bool fGun;
    bool fAy;
    bool fYil;
    Type fVeriTipi;
    string fKodu;

    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    public string Kodu
    {
        get => fKodu;
        set => SetPropertyValue(nameof(Kodu), ref fKodu, value);
    }

    [TypeConverter(typeof(LocalizedClassInfoTypeConverter))]
    [ValueConverter(typeof(TypeToStringConverter))]
    [Size(SizeAttribute.Unlimited)]
    [RuleRequiredField]
    public Type VeriTipi
    {
        get => fVeriTipi;
        set => SetPropertyValue(nameof(VeriTipi), ref fVeriTipi, value);
    }


    public bool Yil
    {
        get => fYil;
        set => SetPropertyValue(nameof(Yil), ref fYil, value);
    }


    public bool Ay
    {
        get => fAy;
        set => SetPropertyValue(nameof(Ay), ref fAy, value);
    }


    public bool Gun
    {
        get => fGun;
        set => SetPropertyValue(nameof(Gun), ref fGun, value);
    }


    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    public string Ayrac
    {
        get => fAyrac;
        set => SetPropertyValue(nameof(Ayrac), ref fAyrac, value);
    }


    public int Numarataj
    {
        get => fNumarataj;
        set => SetPropertyValue(nameof(Numarataj), ref fNumarataj, value);
    }


    public int Deger
    {
        get => fDeger;
        set => SetPropertyValue(nameof(Deger), ref fDeger, value);
    }
}