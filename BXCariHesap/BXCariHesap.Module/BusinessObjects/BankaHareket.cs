//-----------------------------------------------------------------------
// <copyright file="BankaHareket.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using BXCariHesap.Module.Base;

using DevExpress.Xpo;

namespace BXCariHesap.Module.BusinessObjects;

public class BankaHareket(Session fSession) : OperationBaseObject(fSession)
{
    decimal fTediye;
    decimal fTahsilat;
    string fAciklama;
    Banka fBanka;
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


    [Association("Banka-BankaHarekets")]
    public Banka Banka
    {
        get => fBanka;
        set => SetPropertyValue(nameof(Banka), ref fBanka, value);
    }


    [Size(SizeAttribute.DefaultStringMappingFieldSize)]
    public string Aciklama
    {
        get => fAciklama;
        set => SetPropertyValue(nameof(Aciklama), ref fAciklama, value);
    }


    public decimal Tahsilat
    {
        get => fTahsilat;
        set => SetPropertyValue(nameof(Tahsilat), ref fTahsilat, value);
    }


    public decimal Tediye
    {
        get => fTediye;
        set => SetPropertyValue(nameof(Tediye), ref fTediye, value);
    }
}