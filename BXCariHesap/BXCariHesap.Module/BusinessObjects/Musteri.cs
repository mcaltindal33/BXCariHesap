//-----------------------------------------------------------------------
// <copyright file="Stok.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;

namespace BXCariHesap.Module.BusinessObjects
{
    [DefaultClassOptions]
    [XafDisplayName("Müşteri Kartı")]
    [MapInheritance(MapInheritanceType.ParentTable)]
    public class Musteri(Session fSession) : CariHesap(fSession);
}
