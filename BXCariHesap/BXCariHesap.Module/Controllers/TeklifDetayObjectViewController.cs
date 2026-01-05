//-----------------------------------------------------------------------
// <copyright file="TeklifDetayObjectViewController.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using BXCariHesap.Module.BusinessObjects;

using DevExpress.ExpressApp;

using System.Collections;

namespace BXCariHesap.Module.Controllers;

public class TeklifDetayObjectViewController : ObjectViewController<ObjectView, TeklifDetay>
{
    public TeklifDetayObjectViewController()
    {
        TargetObjectType = typeof(TeklifDetay);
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
            foreach(TeklifDetay item in listObject)
            {
                if(item is TeklifDetay obj)
                {
                    Teklif teklif = obj.Teklif;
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
        if(e.Object is TeklifDetay obj)
        {
            if(e.PropertyName == nameof(obj.Stok))
            {
                if(obj.Stok != null)
                {
                    obj.BirimFiyat = obj.Stok.BirimFiyat;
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
                obj.IndirimTutar = obj.IndirimsizTutar * obj.IndirimOran / 100;
            }

            if(e.PropertyName == nameof(obj.IndirimsizTutar) || e.PropertyName == nameof(obj.IndirimTutar))
            {
                obj.Tutar = obj.IndirimsizTutar - obj.IndirimTutar;
            }

            TeklifHesapla(obj.Teklif);
        }
    }

    protected override void OnDeactivated()
    {
        base.OnDeactivated();
        ObjectSpace.ObjectChanged -= ObjectSpace_ObjectChanged;
        ObjectSpace.CustomDeleteObjects += ObjectSpace_CustomDeleteObjects;
    }

    private void TeklifHesapla(Teklif teklif)
    {
        if(teklif == null)
        {
            return;
        }
        teklif.AltToplam = teklif.TeklifDetays.Sum(x => x.IndirimsizTutar);
        teklif.IndirimToplam = teklif.TeklifDetays.Sum(x => x.IndirimTutar);
        teklif.GenelToplam = teklif.TeklifDetays.Sum(x => x.Tutar);
    }
}
