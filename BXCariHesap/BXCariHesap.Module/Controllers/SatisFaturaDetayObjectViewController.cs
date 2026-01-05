//-----------------------------------------------------------------------
// <copyright file="SatisFaturaDetayObjectViewController.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using BXCariHesap.Module.BusinessObjects;

using DevExpress.ExpressApp;

using System.Collections;

namespace BXCariHesap.Module.Controllers;

public class SatisFaturaDetayObjectViewController : ObjectViewController<ObjectView, SatisFaturaDetay>
{
    public SatisFaturaDetayObjectViewController()
    {
        TargetObjectType = typeof(SatisFaturaDetay);
    }

    protected override void OnActivated()
    {
        base.OnActivated();
        ObjectSpace.ObjectChanged += ObjectSpace_ObjectChanged;
        ObjectSpace.CustomDeleteObjects += ObjectSpace_CustomDeleteObjects;
        ObjectSpace.ObjectSaving += ObjectSpace_ObjectSaving;
    }

    protected override void OnDeactivated()
    {
        base.OnDeactivated();
        ObjectSpace.ObjectChanged -= ObjectSpace_ObjectChanged;
        ObjectSpace.CustomDeleteObjects -= ObjectSpace_CustomDeleteObjects;
        ObjectSpace.ObjectSaving -= ObjectSpace_ObjectSaving;
    }

    private void ObjectSpace_ObjectSaving(object sender, ObjectManipulatingEventArgs e)
    {
        if(e.Object is SatisFaturaDetay obj)
        {
            if(obj.StokHareketi == null)
                obj.StokHareketi = ObjectSpace.CreateObject<StokHareket>();
            obj.StokHareketi.Aciklama = obj.Fatura.Aciklama;
            obj.StokHareketi.Cikan = obj.Miktar;
            obj.StokHareketi.Tarih = obj.Fatura.Tarih;
            obj.StokHareketi.Kodu = obj.Fatura.Kodu;
            obj.StokHareketi.Stok = obj.Stok;
            obj.StokHareketi.Target = obj.Fatura;
        }
    }

    private void ObjectSpace_CustomDeleteObjects(object sender, CustomDeleteObjectsEventArgs e)
    {
        if(e.Objects is IList listObject)
        {
            foreach(SatisFaturaDetay item in listObject)
            {
                if(item != null)
                {
                    SatisFatura fatura = item.Fatura;
                    item.StokHareketi?.Delete();
                    item.Delete();
                    ObjectSpace.CommitChanges();
                    SatisFaturaHesapla(fatura);
                    ObjectSpace.CommitChanges();
                    ObjectSpace.Refresh();
                }
            }
        }
    }

    private void ObjectSpace_ObjectChanged(object sender, ObjectChangedEventArgs e)
    {
        if(e.Object is SatisFaturaDetay obj)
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

            SatisFaturaHesapla(obj.Fatura);
        }
    }

    private void SatisFaturaHesapla(SatisFatura fatura)
    {
        if(fatura == null)
        {
            return;
        }
        fatura.AltToplam = fatura.SatisFaturaDetays.Sum(x => x.IndirimsizTutar);
        fatura.IndirimToplam = fatura.SatisFaturaDetays.Sum(x => x.IndirimTutar);
        fatura.GenelToplam = fatura.SatisFaturaDetays.Sum(x => x.Tutar);
    }
}

