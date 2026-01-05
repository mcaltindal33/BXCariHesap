//-----------------------------------------------------------------------
// <copyright file="Teklif.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

using System.ComponentModel;

namespace BXCariHesap.Module.BusinessObjects
{
    [DefaultClassOptions]
    [DefaultProperty(nameof(Kodu))]
    public class Teklif : BaseObject
    {
        public Teklif(Session session) : base(session)
        {
        }


        string fAciklama;
        decimal fGenelToplam;
        decimal fIndirimToplam;
        decimal fAltToplam;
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


        public CariHesap Hesap
        {
            get => fHesap;
            set => SetPropertyValue(nameof(Hesap), ref fHesap, value);
        }

        [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
        [ModelDefault(Genels.EditMask, Genels.FormatN2)]
        public decimal AltToplam
        {
            get => fAltToplam;
            set => SetPropertyValue(nameof(AltToplam), ref fAltToplam, value);
        }

        [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
        [ModelDefault(Genels.EditMask, Genels.FormatN2)]
        public decimal IndirimToplam
        {
            get => fIndirimToplam;
            set => SetPropertyValue(nameof(IndirimToplam), ref fIndirimToplam, value);
        }

        [ModelDefault(Genels.DisplayFormat, Genels.FormatN2)]
        [ModelDefault(Genels.EditMask, Genels.FormatN2)]
        public decimal GenelToplam
        {
            get => fGenelToplam;
            set => SetPropertyValue(nameof(GenelToplam), ref fGenelToplam, value);
        }


        [Size(SizeAttribute.Unlimited)]
        public string Aciklama
        {
            get => fAciklama;
            set => SetPropertyValue(nameof(Aciklama), ref fAciklama, value);
        }

        [Association("Teklif-TeklifDetays")]
        public XPCollection<TeklifDetay> TeklifDetays => GetCollection<TeklifDetay>(nameof(TeklifDetays));
    }
}
