//-----------------------------------------------------------------------
// <copyright file="OperationBaseObjectViewController.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using BXCariHesap.Module.Base;

using DevExpress.ExpressApp;
using DevExpress.ExpressApp.SystemModule;

using System;
using System.Collections.Generic;
using System.Text;


namespace BXCariHesap.Module.Controllers;

public class OperationBaseObjectViewController : ObjectViewController<ListView, OperationBaseObject>
{
    public OperationBaseObjectViewController()
    {
        TargetObjectType = typeof(OperationBaseObject);
    }

    protected override void OnActivated()
    {
        base.OnActivated();
        Frame.GetController<ListViewProcessCurrentObjectController>().CustomProcessSelectedItem += OperationBaseObjectViewController_CustomProcessSelectedItem;
        if(View is ListView)
        {
            LinkUnlinkController controller = Frame.GetController<LinkUnlinkController>();
            if(controller != null)
            {
                controller?.LinkAction.Active.SetItemValue("Edit", false);
                controller?.LinkAction.Active.SetItemValue("Delete", false);
            }
        }
    }

    protected override void OnDeactivated()
    {
        base.OnDeactivated();
        Frame.GetController<ListViewProcessCurrentObjectController>().CustomProcessSelectedItem -= OperationBaseObjectViewController_CustomProcessSelectedItem;
    }

    private void OperationBaseObjectViewController_CustomProcessSelectedItem(
        object sender,
        CustomProcessListViewSelectedItemEventArgs e)
    {
        e.Handled = true;
        object obj = ViewCurrentObject.Target;
        if(obj != null)
        {
            IObjectSpace ios = Application.CreateObjectSpace<OperationBaseObject>();
            e.InnerArgs.ShowViewParameters.CreatedView = Application.CreateDetailView(ios, ios.GetObject(obj));
        }
    }
}
