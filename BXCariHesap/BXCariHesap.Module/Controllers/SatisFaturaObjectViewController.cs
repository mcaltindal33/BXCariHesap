//-----------------------------------------------------------------------
// <copyright file="SatisFaturaObjectViewController.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using BXCariHesap.Module.BusinessObjects;

using DevExpress.ExpressApp;

using System.Collections;

namespace BXCariHesap.Module.Controllers;

public class SatisFaturaObjectViewController : ObjectViewController<ObjectView, SatisFatura>
{
    public SatisFaturaObjectViewController()
    {
        TargetObjectType = typeof(SatisFatura);
    }

    protected override void OnActivated()
    {
        base.OnActivated();
        ObjectSpace.ObjectSaving += ObjectSpace_ObjectSaving;
        ObjectSpace.CustomDeleteObjects += ObjectSpace_CustomDeleteObjects;
    }

    private void ObjectSpace_CustomDeleteObjects(object sender, CustomDeleteObjectsEventArgs e)
    {
        if(e.Objects is IList listObject)
        {
            foreach(SatisFatura fatura in listObject)
            {
                if(fatura != null)
                {
                    foreach(SatisFaturaDetay detay in fatura.SatisFaturaDetays)
                    {
                        detay.StokHareketi.Delete();
                        detay.Delete();
                    }
                    fatura.CariHareketi.Delete();
                    fatura.Delete();
                }
            }
            ObjectSpace.CommitChanges();
            ObjectSpace.Refresh();
        }
    }

    private void ObjectSpace_ObjectSaving(object sender, ObjectManipulatingEventArgs e)
    {
        if(e.Object is SatisFatura obj)
        {
            if(string.IsNullOrEmpty(obj.Kodu))
            {
                obj.Kodu = Genels.KodUrets(ObjectSpace, obj.GetType());
            }

            if(obj.CariHareketi == null)
                obj.CariHareketi = ObjectSpace.CreateObject<HesapHareket>();
            obj.CariHareketi.Tarih = obj.Tarih;
            obj.CariHareketi.Hesap = obj.Hesap;
            obj.CariHareketi.Aciklama = obj.Aciklama;
            obj.CariHareketi.Borc = obj.GenelToplam;
            obj.CariHareketi.Kodu = obj.Kodu;
            obj.CariHareketi.Target = obj;
        }
    }

    protected override void OnDeactivated()
    {
        base.OnDeactivated();
        ObjectSpace.ObjectSaving -= ObjectSpace_ObjectSaving;
    }
}
