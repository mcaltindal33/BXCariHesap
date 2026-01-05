//-----------------------------------------------------------------------
// <copyright file="Genels.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using BXCariHesap.Module.BusinessObjects;

using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.Xpo;

namespace BXCariHesap.Module;

public static class Genels
{
    public const string DisplayFormat = "DisplayFormat";
    public const string EditMask = "EditMask";
    public const string FormatN2 = "N2";

    public static string KodUrets(Session session, Type tipi)
    {
        string kod = string.Empty;
        try
        {
            Kod kods = session.FindObject<Kod>(new BinaryOperator(nameof(Kod.VeriTipi), tipi));
            if(kods != null)
            {
                string fKod = kods.Kodu + kods.Ayrac;
                if(kods.Yil)
                    fKod += DateTime.Now.Year.ToString() + kods.Ayrac;
                if(kods.Ay)
                    fKod += DateTime.Now.Month.ToString() + kods.Ayrac;
                if(kods.Gun)
                    fKod += DateTime.Now.Day.ToString() + kods.Ayrac;
                string format = $"{"0:D"}{kods.Numarataj}";
                fKod = string.Format(format, kods.Deger + 1);
            }
            else
            {
                kods = new Kod(session);
                kods.Deger = 0;
                kods.Numarataj = 8;
                string format = $"{"0:D"}{kods.Numarataj}";
                kod = string.Format(format, kods.Deger + 1);
            }

            kods.Save();
        }
        catch(Exception)
        {
        }
        return kod;
    }

    public static string KodUrets(IObjectSpace ios, Type tipi)
    {
        string kod = string.Empty;
        string format = string.Empty;

        try
        {
            Kod kods = ios.FindObject<Kod>(new BinaryOperator(nameof(Kod.VeriTipi), tipi));
            if(kods != null)
            {
                string fKod = kods.Kodu + kods.Ayrac;
                if(kods.Yil)
                    fKod += DateTime.Now.Year.ToString() + kods.Ayrac;
                if(kods.Ay)
                    fKod += DateTime.Now.Month.ToString() + kods.Ayrac;
                if(kods.Gun)
                    fKod += DateTime.Now.Day.ToString() + kods.Ayrac;
                format = $"{"{0:D"}{kods.Numarataj}{"}"}";
                fKod = string.Format(format, kods.Deger + 1);
            }
            else
            {
                kods = ios.CreateObject<Kod>();
                kods.Deger = 0;
                kods.Numarataj = 8;
                format = $"{"{0:D"}{kods.Numarataj}{"}"}";
                kod = string.Format(format, kods.Deger + 1);
            }

            //ios.CommitChanges();
        }
        catch(Exception)
        {
        }
        return kod;
    }
}
