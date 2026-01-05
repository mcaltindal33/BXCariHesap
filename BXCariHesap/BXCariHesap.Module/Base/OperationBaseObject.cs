//-----------------------------------------------------------------------
// <copyright file="OperationBaseObject.cs" company="PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.">
//     Author: MUSTAFA CAGRI ALTINDAL
//     Copyright (c) PETRODATA BILISIM DANISMANLIK EGITIM ELKTRONIK OTMASYON SAN VE TIC. LTD. STI.. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;
using DevExpress.Xpo.Helpers;

using System.Collections;
using System.ComponentModel;

namespace BXCariHesap.Module.Base;

[NonPersistent]
[MemberDesignTimeVisibility(false)]
public abstract class OperationBaseObject : BaseObject
{
    public OperationBaseObject(Session fSession) : base(fSession)
    {
    }
    public OperationBaseObject(Session fSession, object fTarget) : base(fSession)
    {
    }

    public OperationBaseObject(IXPSimpleObject fTarget) : this(fTarget.Session, fTarget)
    {
    }

    [Description("Gets whether the object referenced by this instance has been garbage collected.")]
    [NonPersistent]
    public bool IsAlive => Target != null;

    [Description("Gets or sets the object referenced by the current XPWeakReference instance.")]
    [NonPersistent]
    public object Target
    {
        get
        {
            if(TargetKeyValue == null)
                return null;
            if(!TargetType.IsValidType)
                return null;
            return Session.GetObjectByKey(TargetType.TypeClassInfo, TargetKeyValue);
        }
        set
        {
            if(value == null)
            {
                TargetType = null;
                TargetKeyValue = null;
            }
            else if(Session.IsNewObject(value))
            {
                TargetType = Session.GetObjectType(value);
                TargetKeyValue = Session.GetKeyValue(value);
            }
            else
            {
                TargetType = Session.GetObjectType(value);
                TargetKeyValue = Session.GetKeyValue(value);
            }
            OnChanged();
        }
    }

    [NonPersistent]
    protected object TargetKeyValue;

    [Persistent("TargetType")]
    [Obsolete("For internal use only (Medium Trust)", true)]
    [Browsable(false)]
    [MemberDesignTimeVisibility(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public XPObjectType TargetType_
    {
        get => TargetType;
        set => TargetType = value;
    }

    [Persistent("TargetKey")]
    [Obsolete("For internal use only (Medium Trust)", true)]
    [Browsable(false)]
    [MemberDesignTimeVisibility(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public string TargetKey_
    {
        get => TargetKey;
        set => TargetKey = value;
    }

    XPObjectType _TargetType;

    [PersistentAlias("TargetType_")]
    protected XPObjectType TargetType
    {
        get => _TargetType;
        set => _TargetType = value;
    }

    [PersistentAlias("TargetKey_")]
    protected virtual string TargetKey
    {
        get => KeyToString(TargetKeyValue);
        set => TargetKeyValue = StringToKey(value);
    }


    public static string KeyToString(object key)
    {
        if(key == null)
            return null;
        ICollection elements = key as IdList;
        if(elements == null)
        {
            elements = new object[] { key };
        }
        if(elements.Count == 0)
            return null;
        string result = string.Empty;
        foreach(object obj in elements)
        {
            string subResult = SimpleKeyToString(obj);
            if(result.Length > 0)
                result += ',';
            result += subResult;
        }
        return result;
    }

    public static object StringToKey(string s)
    {
        if(s == null)
            return null;
        if(s.Length == 0)
            return null;
        ICollection strings = SplitStringToSimplePairs(s);
        IdList result = new IdList();
        foreach(object[] pair in strings)
        {
            result.Add(SimpleStringToKey((string)pair[0], (string)pair[1]));
        }
        if(result.Count == 0)
            return null;
        if(result.Count == 1)
            return result[0];
        return result;
    }

    static ICollection SplitStringToSimplePairs(string s)
    {
        ArrayList result = new ArrayList();
        DevExpress.Data.Filtering.Helpers.CriteriaLexer lexer = new DevExpress.Data.Filtering.Helpers.CriteriaLexer(
            new System.IO.StringReader(s));
        if(lexer.Advance())
        {
            for(; ; )
            {
                DevExpress.Data.Filtering.OperandProperty prop = lexer.CurrentValue as DevExpress.Data.Filtering.OperandProperty;
                if(ReferenceEquals(prop, null))
                    throw new ArgumentException();
                if(!lexer.Advance())
                    throw new ArgumentException();
                DevExpress.Data.Filtering.OperandValue val = lexer.CurrentValue as DevExpress.Data.Filtering.OperandValue;
                if(ReferenceEquals(val, null))
                    throw new ArgumentException();
                result.Add(new object[] { prop.PropertyName, val.Value });
                if(!lexer.Advance())
                    break;
                if(lexer.CurrentToken != ',')
                    throw new ArgumentException();
                if(!lexer.Advance())
                    throw new ArgumentException();
            }
        }
        return result;
    }

    static string SimpleKeyToString(object key)
    {
        if(key == null)
            throw new ArgumentNullException();
        string typeString;
        string val;
        if(key is Guid)
        {
            typeString = "Guid";
            val = ((Guid)key).ToString();
        }
        else if(key is IConvertible)
        {
            typeString = Type.GetTypeCode(key.GetType()).ToString();
            val = Convert.ToString(key, System.Globalization.CultureInfo.InvariantCulture);
        }
        else
            throw new ArgumentException();
        object q = new DevExpress.Data.Filtering.OperandProperty(typeString);
        object w = new DevExpress.Data.Filtering.OperandValue(val);
        return $"{q}{w}";
    }

    static object SimpleStringToKey(string typeCodeString, string value)
    {
        if(typeCodeString == "Guid")
            return new Guid(value);
        TypeCode typeCode = (TypeCode)Enum.Parse(typeof(TypeCode), typeCodeString, false);
        return Convert.ChangeType(value, typeCode, System.Globalization.CultureInfo.InvariantCulture);
    }
}
