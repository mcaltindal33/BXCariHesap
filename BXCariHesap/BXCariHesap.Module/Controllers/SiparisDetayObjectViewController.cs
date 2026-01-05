//-----------------------------------------------------------------------
// <copyright file="SiparisDetayObjectViewController.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using BXCariHesap.Module.BusinessObjects;

using DevExpress.ExpressApp;

using System.Collections;

namespace BXCariHesap.Module.Controllers;

public class SiparisDetayObjectViewController : ObjectViewController<ObjectView, SiparisDetay>
{
    public SiparisDetayObjectViewController()
    {
        TargetObjectType = typeof(SiparisDetay);
    }

    protected override void OnActivated()
    {
        base.OnActivated();
        ObjectSpace.ObjectChanged += ObjectSpace_ObjectChanged;
        ObjectSpace.CustomDeleteObjects += ObjectSpace_CustomDeleteObjects;
    }

    private void ObjectSpace_CustomDeleteObjects(object sender, CustomDeleteObjectsEventArgs e)
    {
        if(e.Objects is IList listObject)
        {
            foreach(SiparisDetay item in listObject)
            {
                if(item is SiparisDetay obj)
                {
                    Siparis teklif = obj.Siparis;
                    obj.Delete();
                    ObjectSpace.CommitChanges();
                    TeklifHesapla(teklif);
                    ObjectSpace.CommitChanges();
                    ObjectSpace.Refresh();
                }
            }
        }
    }

    private void ObjectSpace_ObjectChanged(object sender, ObjectChangedEventArgs e)
    {
        if(e.Object is SiparisDetay obj)
        {
            if(e.PropertyName == nameof(obj.Urun))
            {
                if(obj.Urun != null)
                {
                    obj.BirimFiyat = obj.Urun.BirimFiyat;
                }
                else
                {
                    obj.BirimFiyat = 0;
                }
            }

            if(e.PropertyName == nameof(obj.Miktar) || e.PropertyName == nameof(obj.BirimFiyat))
            {
                obj.IndirimsizTutar = obj.Miktar * obj.BirimFiyat;
            }

            if(e.PropertyName == nameof(obj.IndirimOran) || e.PropertyName == nameof(obj.IndirimsizTutar))
            {
                obj.Indirimtutar = obj.IndirimsizTutar * obj.IndirimOran / 100;
            }

            if(e.PropertyName == nameof(obj.IndirimsizTutar) || e.PropertyName == nameof(obj.Indirimtutar))
            {
                obj.Tutar = obj.IndirimsizTutar - obj.Indirimtutar;
            }

            TeklifHesapla(obj.Siparis);
        }
    }

    protected override void OnDeactivated()
    {
        base.OnDeactivated();
        ObjectSpace.ObjectChanged -= ObjectSpace_ObjectChanged;
        ObjectSpace.CustomDeleteObjects += ObjectSpace_CustomDeleteObjects;
    }

    private void TeklifHesapla(Siparis teklif)
    {
        if(teklif == null)
        {
            return;
        }
        teklif.AltToplam = teklif.SiparisDetays.Sum(x => x.IndirimsizTutar);
        teklif.IndirimToplam = teklif.SiparisDetays.Sum(x => x.Indirimtutar);
        teklif.GenelToplam = teklif.SiparisDetays.Sum(x => x.Tutar);
    }
}
