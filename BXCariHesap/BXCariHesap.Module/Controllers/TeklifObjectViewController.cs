//-----------------------------------------------------------------------
// <copyright file="TeklifObjectViewController.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using BXCariHesap.Module.BusinessObjects;

using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;

namespace BXCariHesap.Module.Controllers;

public class TeklifObjectViewController : ObjectViewController<ObjectView, Teklif>
{
    public SimpleAction SipariseDonustur { get; set; }

    public TeklifObjectViewController()
    {
        TargetObjectType = typeof(Teklif);

        SipariseDonustur = new SimpleAction(
            this,
            nameof(SipariseDonustur),
            DevExpress.Persistent.Base.PredefinedCategory.View)
        {
            Caption = "Siparişe Dönüştür",
            ImageName = "Action_ConvertTo",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject,
            ConfirmationMessage = "Seçili teklifi siparişe dönüştürmek istediğinize emin misiniz?",
            ToolTip = "Seçili teklifi siparişe dönüştür"
        };
        SipariseDonustur.Execute += SipariseDonustur_Execute;
    }

    private void SipariseDonustur_Execute(object sender, SimpleActionExecuteEventArgs e)
    {
        IObjectSpace ios = Application.CreateObjectSpace(typeof(Siparis));
        if(e.CurrentObject is Teklif fTeklif)
        {
            Teklif teklif = ios.GetObject<Teklif>(fTeklif);
            Siparis siparis = ios.CreateObject<Siparis>();
            siparis.Hesap = teklif.Hesap;
            siparis.Teklif = teklif;
            siparis.Tarih = DateTime.Now;
            siparis.AltToplam = teklif.AltToplam;
            siparis.IndirimToplam = teklif.IndirimToplam;
            siparis.GenelToplam = teklif.GenelToplam;
            foreach(TeklifDetay teklifDetay in teklif.TeklifDetays)
            {
                SiparisDetay siparisDetay = ios.CreateObject<SiparisDetay>();
                siparisDetay.Urun = teklifDetay.Stok;
                siparisDetay.Miktar = teklifDetay.Miktar;
                siparisDetay.BirimFiyat = teklifDetay.BirimFiyat;
                siparisDetay.IndirimOran = teklifDetay.IndirimOran;
                siparisDetay.Indirimtutar = teklifDetay.IndirimTutar;
                siparisDetay.Tutar = teklifDetay.Tutar;
                siparis.SiparisDetays.Add(siparisDetay);
            }
            ios.CommitChanges();
            e.ShowViewParameters.CreatedView = Application.CreateDetailView(ios, siparis);
        }
    }
}